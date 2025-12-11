using location_de_voiture.access_au_donnees.data;
using location_de_voiture.core.Interfaces;
using location_de_voiture.enums;
using location_de_voiture.models;
using Microsoft.EntityFrameworkCore;

namespace location_de_voiture.access_au_donnees.repositories;

public class LocationRepository:Repository<Location>,ILocationRepository
{
    public LocationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Location>> GetRentalsByClientAsync(int clientId)
        {
            return await _context.Locations
                .Include(r => r.Client)
                .Include(r => r.Vehicule)
                    .ThenInclude(v => v.Type)
                .Include(r => r.Payments)
                .Where(r => r.ClientId == clientId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Location>> GetRentalsByVehicleAsync(int vehicleId)
        {
            return await _context.Locations
                .Include(r => r.Client)
                .Include(r => r.Vehicule)
                .Include(r => r.Payments)
                .Where(r => r.VehiculeId == vehicleId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Location>> GetActiveRentalsAsync()
        {
            return await _context.Locations
                .Include(r => r.Client)
                .Include(r => r.Vehicule)
                    .ThenInclude(v => v.Type)
                .Include(r => r.Payments)
                .Where(r => r.Status == status_location.en_cours || 
                           r.Status == status_location.Confirme)
                .ToListAsync();
        }

        public async Task<IEnumerable<Location>> GetRentalsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Locations
                .Include(r => r.Client)
                .Include(r => r.Vehicule)
                .Include(r => r.Payments)
                .Where(r => r.date_debut >= startDate && r.date_debut <= endDate)
                .OrderBy(r => r.date_debut)
                .ToListAsync();
        }

        public override async Task<IEnumerable<Location>> GetAllAsync()
        {
            return await _context.Locations
                .Include(r => r.Client)
                .Include(r => r.Vehicule)
                    .ThenInclude(v => v.Type)
                .Include(r => r.Payments)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
}