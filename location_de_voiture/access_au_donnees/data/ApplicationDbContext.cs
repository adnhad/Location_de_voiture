using location_de_voiture.models;
using Microsoft.EntityFrameworkCore;

namespace location_de_voiture.access_au_donnees.data;

public class ApplicationDbContext : DbContext 
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Vehicule> Vehicules { get; set; }
        public DbSet<Type_Vehicule> VehicleTypes { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Paiment> Paiments { get; set; }
        public DbSet<Alert> Alerts { get; set; }
        public DbSet<Tarif> Tarifs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                
                entity.HasOne(e => e.Employee)
                    .WithOne(e => e.User)
                    .HasForeignKey<Employee>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Client)
                    .WithOne(e => e.User)
                    .HasForeignKey<Client>(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Employee Configuration
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Prenom).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Position).HasMaxLength(50);
                entity.Property(e => e.Salaire).HasColumnType("decimal(10,2)");
            });
            
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("Clients");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Prenom).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Addresse).HasMaxLength(200);
                entity.Property(e => e.Ville).HasMaxLength(50);
                entity.Property(e => e.CodePostal).HasMaxLength(10);
                entity.Property(e => e.Numero_du_permis).HasMaxLength(50);
                entity.HasIndex(e => e.Email);
            });

            // VehicleType Configuration
            modelBuilder.Entity<Type_Vehicule>(entity =>
            {
                entity.ToTable("VehicleTypes");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

           
            modelBuilder.Entity<Vehicule>(entity =>
            {
                entity.ToTable("Vehicles");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.marque).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Modele).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Numero_enregistrement).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Couleur).HasMaxLength(30);
                entity.Property(e => e.FuelType).HasMaxLength(20);
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.HasIndex(e => e.Numero_enregistrement).IsUnique();
                
                entity.HasOne(e => e.Type)
                    .WithMany(e => e.Vehicles)
                    .HasForeignKey(e => e.VehicleTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            modelBuilder.Entity<Tarif>(entity =>
            {
                entity.ToTable("Tariffs");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.tarif_journalier).HasColumnType("decimal(10,2)");
                entity.Property(e => e.tarif_hebdo).HasColumnType("decimal(10,2)");
                entity.Property(e => e.tarif_mensuelle).HasColumnType("decimal(10,2)");
                entity.Property(e => e.DepositAmount).HasColumnType("decimal(10,2)");
                
                entity.HasOne(e => e.Vehicle)
                    .WithMany(e => e.Tarifs)
                    .HasForeignKey(e => e.VehicleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Rentals");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.montant_total).HasColumnType("decimal(10,2)");
                entity.Property(e => e.montant_depose).HasColumnType("decimal(10,2)");
                entity.Property(e => e.PickupLocation).HasMaxLength(200);
                entity.Property(e => e.location_retour).HasMaxLength(200);
                entity.Property(e => e.QrCode).HasMaxLength(500);
                
                entity.HasOne(e => e.Client)
                    .WithMany(e => e.Locations)
                    .HasForeignKey(e => e.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Vehicule)
                    .WithMany(e => e.Locations)
                    .HasForeignKey(e => e.VehiculeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            
            modelBuilder.Entity<Paiment>(entity =>
            {
                entity.ToTable("Payments");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.montant).HasColumnType("decimal(10,2)");
                entity.Property(e => e.method_paiment).HasMaxLength(50);
                entity.Property(e => e.TransactionReference).HasMaxLength(100);
                
                entity.HasOne(e => e.Rental)
                    .WithMany(e => e.Payments)
                    .HasForeignKey(e => e.locationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            
            modelBuilder.Entity<Alert>(entity =>
            {
                entity.ToTable("MaintenanceAlerts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.type_alert).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Cout).HasColumnType("decimal(10,2)");
                
                entity.HasOne(e => e.Vehicle)
                    .WithMany(e => e.Alerts)
                    .HasForeignKey(e => e.VehicleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
}