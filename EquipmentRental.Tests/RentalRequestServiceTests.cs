using EquipmentRental.Data;
using EquipmentRental.Models;
using EquipmentRental.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentRental.Tests
{
    public class RentalRequestServiceTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task ApproveRequestAsync_ShouldReduceEquipmentQuantity()
        {
            var context = GetDbContext();

            var equipment = new EquipmentItem
            {
                Name = "Laptop",
                Description = "Test laptop",
                AvailableQuantity = 10,
                ImageUrl = "",
                Condition = "ново"
            };

            context.EquipmentItems.Add(equipment);
            await context.SaveChangesAsync();

            var request = new RentalRequest
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(2),
                Comment = "Test request",
                Status = "В изчакване",
                UserId = 1
            };

            context.RentalRequests.Add(request);
            await context.SaveChangesAsync();

            var requestItem = new RentalRequestItem
            {
                RentalRequestId = request.Id,
                EquipmentItemId = equipment.Id,
                Quantity = 3,
                RentalRequest = request,
                EquipmentItem = equipment
            };

            context.RentalRequestItems.Add(requestItem);
            await context.SaveChangesAsync();

            var service = new RentalRequestService(context);

            var success = await service.ApproveRequestAsync(request);

            Assert.True(success);
            Assert.Equal("Одобрена", request.Status);
            Assert.Equal(7, equipment.AvailableQuantity);
        }
    }
}