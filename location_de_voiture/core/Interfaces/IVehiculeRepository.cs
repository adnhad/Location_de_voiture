using location_de_voiture.models;

namespace location_de_voiture.core.Interfaces;

public interface IVehiculeRepository:IRepository<Vehicule>
{
    Task<IEnumerable<Vehicule>> GetVehiculeDisponibleAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Vehicule>> RechercheVehiculesAsync(string searchTerm);
    Task<Vehicule> GetByRegistrationNumberAsync(string registrationNumber);
}