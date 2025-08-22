using BananaChat.API.Models;

namespace BananaChat.API.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string emailAddress);
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> EmailExistsAsync(string emailAddress);
    Task<bool> UsernameExistsAsync(string username);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
} 