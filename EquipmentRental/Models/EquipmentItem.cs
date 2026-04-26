using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models
{
    public class EquipmentItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int AvailableQuantity { get; set; }

        [MaxLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        [MaxLength(32)]
        public string Condition { get; set; } = string.Empty;

        public ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
    }
}