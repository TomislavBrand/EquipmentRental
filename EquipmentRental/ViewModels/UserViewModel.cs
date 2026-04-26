using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете потребителско име")]
        [MaxLength(32)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете парола")]
        [MaxLength(64)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете име")]
        [MaxLength(32)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете фамилия")]
        [MaxLength(32)]
        public string LastName { get; set; } = string.Empty;
    }
}