using EquipmentRental.Data;
using EquipmentRental.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Services
{
    public class RentalRequestService
    {
        private readonly ApplicationDbContext context;

        public RentalRequestService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<int> GetRequestsCountAsync()
        {
            return await context.RentalRequests.CountAsync();
        }

        public async Task<int> GetPendingRequestsCountAsync()
        {
            return await context.RentalRequests
                .CountAsync(r => r.Status == "В изчакване");
        }

        public async Task<List<RentalRequest>> GetAllRequestsAsync()
        {
            return await context.RentalRequests
                .Include(r => r.User)
                .Include(r => r.RentalRequestItems)
                .ThenInclude(ri => ri.EquipmentItem)
                .ToListAsync();
        }

        public async Task<List<RentalRequest>> GetUserRequestsAsync(int userId)
        {
            return await context.RentalRequests
                .Include(r => r.RentalRequestItems)
                .ThenInclude(ri => ri.EquipmentItem)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<RentalRequest?> GetByIdAsync(int id)
        {
            return await context.RentalRequests
                .Include(r => r.RentalRequestItems)
                .ThenInclude(ri => ri.EquipmentItem)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<RentalRequest?> GetUserRequestByIdAsync(int id, int userId)
        {
            return await context.RentalRequests
                .Include(r => r.RentalRequestItems)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        }

        public async Task AddRequestAsync(RentalRequest request)
        {
            context.RentalRequests.Add(request);
            await context.SaveChangesAsync();
        }

        public async Task AddRequestItemAsync(RentalRequestItem item)
        {
            context.RentalRequestItems.Add(item);
            await context.SaveChangesAsync();
        }

        public async Task DeleteRequestAsync(RentalRequest request)
        {
            context.RentalRequestItems.RemoveRange(request.RentalRequestItems);
            context.RentalRequests.Remove(request);
            await context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
        public async Task<bool> ApproveRequestAsync(RentalRequest request)
        {
            foreach (var item in request.RentalRequestItems)
            {
                if (item.EquipmentItem == null)
                {
                    return false;
                }

                if (item.Quantity > item.EquipmentItem.AvailableQuantity)
                {
                    return false;
                }
            }

            foreach (var item in request.RentalRequestItems)
            {
                item.EquipmentItem!.AvailableQuantity -= item.Quantity;
            }

            request.Status = "Одобрена";

            await context.SaveChangesAsync();

            return true;
        }
    }
}