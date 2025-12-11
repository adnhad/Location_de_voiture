using location_de_voiture.access_au_donnees.data;
using location_de_voiture.core.Interfaces;
using location_de_voiture.enums;
using location_de_voiture.models;
using Microsoft.EntityFrameworkCore;

namespace location_de_voiture.access_au_donnees.repositories;

public class PaimentRepository:Repository<Paiment>, IPaimentRepository
{
    public PaimentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Paiment>> GetPaymentsByRentalAsync(int rentalId)
    {
        return await _context.Paiments
            .Where(p => p.locationId == rentalId)
            .OrderBy(p => p.PaymentDate)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.Paiments
            .Where(p => p.Status == status_paiment.Complete);

        if (startDate.HasValue)
            query = query.Where(p => p.PaymentDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(p => p.PaymentDate <= endDate.Value);

        return await query.SumAsync(p => p.montant);
    }
}