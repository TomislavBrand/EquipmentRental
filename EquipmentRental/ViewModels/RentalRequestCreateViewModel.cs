using System.ComponentModel.DataAnnotations;
using EquipmentRental.Models;

namespace EquipmentRental.ViewModels
{
    public class RentalRequestCreateViewModel
    {
        [Required(ErrorMessage = "Въведете начална дата")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Въведете крайна дата")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Въведете коментар")]
        [MaxLength(255)]
        public string Comment { get; set; } = string.Empty;

        public List<EquipmentItem> EquipmentItems { get; set; } = new List<EquipmentItem>();

        public Dictionary<int, int> Quantities { get; set; } = new Dictionary<int, int>();
    }
}