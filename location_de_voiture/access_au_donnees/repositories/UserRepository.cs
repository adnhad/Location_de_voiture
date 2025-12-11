using location_de_voiture.access_au_donnees.data;
using location_de_voiture.core.Interfaces;
using location_de_voiture.models;
using Microsoft.EntityFrameworkCore;

namespace location_de_voiture.access_au_donnees.repositories;

public class UserRepository : Repository<User>,IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .Include(u => u.Employee)
            .Include(u => u.Client)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        return await _context.Users
            .Include(u => u.Employee)
            .Include(u => u.Client)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> ValidateCredentialsAsync(string username, string password)
    {
        var user = await GetByUsernameAsync(username);
        if (user == null || !user.IsActive)
            return false;

        // Password validation logic will be implemented in Application layer
        return true;
    }   
}