using location_de_voiture.models;

namespace location_de_voiture.core.Interfaces;

public interface IClientRepository:IRepository<Client>
{
    Task<Client> GetByEmailAsync(string email);
    Task<IEnumerable<Client>> RechercheClientsAsync(string searchTerm);
}