using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models
{
    public class RentalRequest
    {
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(255)]
        public string Comment { get; set; } = string.Empty;

        [Required]
        [MaxLength(32)]
        public string Status { get; set; } = "В изчакване";

        public int UserId { get; set; }

        public User? User { get; set; }

        public ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
    }
}