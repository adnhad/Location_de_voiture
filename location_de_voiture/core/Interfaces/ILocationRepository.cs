using location_de_voiture.models;

namespace location_de_voiture.core.Interfaces;

public interface ILocationRepository: IRepository<Location>
{
    Task<IEnumerable<Location>> GetRentalsByClientAsync(int clientId);
    Task<IEnumerable<Location>> GetRentalsByVehicleAsync(int vehicleId);
    Task<IEnumerable<Location>> GetActiveRentalsAsync();
    Task<IEnumerable<Location>> GetRentalsByDateRangeAsync(DateTime startDate, DateTime endDate);
}