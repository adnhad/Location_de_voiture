using location_de_voiture.models;

namespace location_de_voiture.core.Interfaces;

public interface IPaimentRepository:IRepository<Paiment>
{
    Task<IEnumerable<Paiment>> GetPaymentsByRentalAsync(int rentalId);
    Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null);
}