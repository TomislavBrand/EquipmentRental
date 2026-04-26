using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Въведете потребителско име")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете парола")]
        public string Password { get; set; } = string.Empty;
    }
}