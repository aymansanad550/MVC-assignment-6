using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemG02.ViewModels
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Choose a member")]
        public int MemberId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choose a plan")]
        public int PlanId { get; set; }

        // Optional: empty means today. A date before today is rejected.
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
    }
}
