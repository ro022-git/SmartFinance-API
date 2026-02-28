using SmartFinance.API.Modules.Auth.Entities;

namespace SmartFinance.API.Modules.Auth.Repositories;

public interface IAuthRepository
{
    Task<User> GetUserByUsernameAsync(string username);
    Task<User> GetUserByEmailAsync(string email);
    Task<bool> UserExistsAsync(string username, string email);
    Task<User> CreateUserAsync(User user);
    Task UpdateUserAsync(User user);
}
