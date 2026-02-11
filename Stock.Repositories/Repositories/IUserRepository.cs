using Stock.Entities.Models;

namespace Stock.Repositories.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetUserByEmailAndPasswordAsync(string email, string passwordHash);
        Task CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
    }
}
