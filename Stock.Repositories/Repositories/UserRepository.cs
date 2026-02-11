using Microsoft.EntityFrameworkCore;
using Stock.Entities.Models;
using Stock.Repositories.Basis;
using Stock.Repositories.DBContext;

namespace Stock.Repositories.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(StockContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserByEmailAndPasswordAsync(string email, string passwordHash)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Email == email && u.PasswordHash == passwordHash);
        }

        public async Task CreateUserAsync(User user)
        {
            await CreateAsync(user);
        }

        public async Task UpdateUserAsync(User user)
        {
            await UpdateAsync(user);
        }
    }
}
