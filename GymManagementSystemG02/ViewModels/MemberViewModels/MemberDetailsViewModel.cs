namespace GymManagementSystemG02.ViewModels
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
