using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(32)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(64)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MaxLength(32)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(32)]
        public string LastName { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public Role? Role { get; set; }

        public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
    }
}