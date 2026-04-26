using EquipmentRental.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EquipmentItem> EquipmentItems { get; set; }
        public DbSet<RentalRequest> RentalRequests { get; set; }
        public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite key for many-to-many table
            modelBuilder.Entity<RentalRequestItem>()
                .HasKey(x => new { x.RentalRequestId, x.EquipmentItemId });

            modelBuilder.Entity<RentalRequestItem>()
                .HasOne(x => x.RentalRequest)
                .WithMany(x => x.RentalRequestItems)
                .HasForeignKey(x => x.RentalRequestId);

            modelBuilder.Entity<RentalRequestItem>()
                .HasOne(x => x.EquipmentItem)
                .WithMany(x => x.RentalRequestItems)
                .HasForeignKey(x => x.EquipmentItemId);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = "admin123",
                    FirstName = "System",
                    LastName = "Administrator",
                    RoleId = 1
                }
            );
        }
    }
}