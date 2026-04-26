using EquipmentRental.Data;
using EquipmentRental.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Services
{
    public class EquipmentService
    {
        private readonly ApplicationDbContext context;

        public EquipmentService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<EquipmentItem>> GetAllAsync()
        {
            return await context.EquipmentItems.ToListAsync();
        }

        public async Task<List<EquipmentItem>> SearchAsync(string? search)
        {
            var query = context.EquipmentItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.Contains(search));
            }

            return await query.ToListAsync();
        }

        public async Task<List<EquipmentItem>> GetAvailableAsync()
        {
            return await context.EquipmentItems
                .Where(e => e.AvailableQuantity > 0)
                .ToListAsync();
        }

        public async Task<int> GetEquipmentCountAsync()
        {
            return await context.EquipmentItems.CountAsync();
        }

        public async Task<EquipmentItem?> GetByIdAsync(int id)
        {
            return await context.EquipmentItems.FindAsync(id);
        }

        public async Task AddAsync(EquipmentItem item)
        {
            context.EquipmentItems.Add(item);
            await context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(EquipmentItem item)
        {
            context.EquipmentItems.Remove(item);
            await context.SaveChangesAsync();
        }
    }
}