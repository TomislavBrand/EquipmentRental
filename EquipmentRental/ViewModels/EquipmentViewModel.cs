using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.ViewModels
{
    public class EquipmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете име")]
        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете описание")]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Количеството не може да е отрицателно")]
        public int AvailableQuantity { get; set; }

        [MaxLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете състояние")]
        [MaxLength(32)]
        public string Condition { get; set; } = string.Empty;
    }
}