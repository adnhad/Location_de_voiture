using location_de_voiture.models;

namespace location_de_voiture.core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User> GetByUsernameAsync(string username);
    Task<User> GetByEmailAsync(string email);
    Task<bool> ValidateCredentialsAsync(string username, string password);
}