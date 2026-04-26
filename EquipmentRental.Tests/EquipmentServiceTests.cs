using EquipmentRental.Data;
using EquipmentRental.Models;
using EquipmentRental.Services;
using Microsoft.EntityFrameworkCore;

using Xunit;

namespace EquipmentRental.Tests
{
    public class EquipmentServiceTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddAsync_ShouldAddEquipment()
        {
            var context = GetDbContext();
            var service = new EquipmentService(context);

            var item = new EquipmentItem
            {
                Name = "Laptop",
                Description = "Test laptop",
                AvailableQuantity = 5,
                ImageUrl = "",
                Condition = "ново"
            };

            await service.AddAsync(item);

            var result = await context.EquipmentItems.ToListAsync();

            Assert.Single(result);
            Assert.Equal("Laptop", result[0].Name);
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnMatchingEquipment()
        {
            var context = GetDbContext();
            var service = new EquipmentService(context);

            context.EquipmentItems.Add(new EquipmentItem
            {
                Name = "Projector",
                Description = "Test projector",
                AvailableQuantity = 2,
                ImageUrl = "",
                Condition = "използвано"
            });

            context.EquipmentItems.Add(new EquipmentItem
            {
                Name = "Camera",
                Description = "Test camera",
                AvailableQuantity = 1,
                ImageUrl = "",
                Condition = "ново"
            });

            await context.SaveChangesAsync();

            var result = await service.SearchAsync("Projector");

            Assert.Single(result);
            Assert.Equal("Projector", result[0].Name);
        }
    }
}