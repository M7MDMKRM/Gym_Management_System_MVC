using System.ComponentModel.DataAnnotations;

namespace MVC_Gym.ViewModels.Sessions
{
    public class UpdateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 200 characters")]
        public string Description { get; set; } = default!;

        [Display(Name = "Trainer")]
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
    }
}
