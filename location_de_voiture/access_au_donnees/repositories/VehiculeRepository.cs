using location_de_voiture.access_au_donnees.data;
using location_de_voiture.core.Interfaces;
using location_de_voiture.enums;
using location_de_voiture.models;
using Microsoft.EntityFrameworkCore;

namespace location_de_voiture.access_au_donnees.repositories;

public class VehiculeRepository:Repository<Vehicule> ,IVehiculeRepository
{
    public VehiculeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Vehicule>> GetVehiculeDisponibleAsync(DateTime startDate, DateTime endDate)
        {
            var rentedVehicleIds = await _context.Locations
                .Where(r => r.Status != status_location.Complete && 
                           r.Status != status_location.Annule &&
                           ((r.date_debut <= endDate && r.date_fin >= startDate)))
                .Select(r => r.VehiculeId)
                .ToListAsync();

            return await _context.Vehicules
                .Include(v => v.Type)
                .Include(v => v.Tarifs.Where(t => t.IsActive))
                .Where(v => v.Status == status_vehicule.Disponible && 
                           !rentedVehicleIds.Contains(v.Id))
                .ToListAsync();
        }

        public async Task<IEnumerable<Vehicule>> RechercheVehiculesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Vehicules
                .Include(v => v.Type)
                .Where(v => v.marque.Contains(searchTerm) ||
                           v.Modele.Contains(searchTerm) ||
                           v.Numero_enregistrement.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<Vehicule> GetByRegistrationNumberAsync(string registrationNumber)
        {
            return await _context.Vehicules
                .Include(v => v.Type)
                .Include(v => v.Tarifs.Where(t => t.IsActive))
                .FirstOrDefaultAsync(v => v.Numero_enregistrement == registrationNumber);
        }

        public override async Task<IEnumerable<Vehicule>> GetAllAsync()
        {
            return await _context.Vehicules
                .Include(v => v.Type)
                .Include(v => v.Tarifs.Where(t => t.IsActive))
                .ToListAsync();
        }
}