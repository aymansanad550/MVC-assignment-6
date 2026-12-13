using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemG02.ViewModels
{
    public class CreateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 200 characters")]
        public string Description { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer")]
        public int TrainerId { get; set; }

        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End")]
        public DateTime EndDate { get; set; }
    }
}
