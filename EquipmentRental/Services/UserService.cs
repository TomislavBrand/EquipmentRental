using EquipmentRental.Data;
using EquipmentRental.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext context;

        public UserService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await context.Users
                .Include(u => u.Role)
                .ToListAsync();
        }

        public async Task<int> GetUsersCountAsync()
        {
            return await context.Users.CountAsync();
        }

        public async Task<User?> GetUserByLoginAsync(string username, string password)
        {
            return await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await context.Users.AnyAsync(u => u.Username == username);
        }

        public async Task AddUserAsync(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await context.Users.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(User user)
        {
            context.Users.Remove(user);
            await context.SaveChangesAsync();
        }
    }
}