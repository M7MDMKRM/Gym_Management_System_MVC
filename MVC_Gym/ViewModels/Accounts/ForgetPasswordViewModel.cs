using System.ComponentModel.DataAnnotations;

namespace MVC_Gym.ViewModels.Accounts
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = default!;
    }
}
