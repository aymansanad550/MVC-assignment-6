using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemG02.ViewModels
{
    public class UpdatePlanViewModel
    {
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = null!;

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }
    }
}
