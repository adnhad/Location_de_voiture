using location_de_voiture.access_au_donnees.data;
using location_de_voiture.core.Interfaces;
using location_de_voiture.models;
using Microsoft.EntityFrameworkCore;

namespace location_de_voiture.access_au_donnees.repositories;

public class ClientRepository:Repository<Client>,IClientRepository
{
    public ClientRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Client> GetByEmailAsync(string email)
    {
        return await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Email == email);
    }
    

    public async Task<IEnumerable<Client>> RechercheClientsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        return await _context.Clients
            .Where(c => c.Prenom.Contains(searchTerm) ||
                        c.Nom.Contains(searchTerm) ||
                        c.Email.Contains(searchTerm) ||
                        c.Phone.Contains(searchTerm))
            .ToListAsync();
    }

    public override async Task<IEnumerable<Client>> GetAllAsync()
    {
        return await _context.Clients
            .Include(c => c.User)
            .ToListAsync();
    }  
}