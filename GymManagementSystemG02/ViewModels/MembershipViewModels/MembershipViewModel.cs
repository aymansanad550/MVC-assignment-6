namespace GymManagementSystemG02.ViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = null!;
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Active = running now, Upcoming = starts later, Expired = already ended
        public string Status { get; set; } = null!;

        public string PeriodDisplay => $"{StartDate:dd MMM yyyy} - {EndDate:dd MMM yyyy}";

        // How much of the membership is used, for the progress bar on the index page
        public int TotalDays => Math.Max(1, (EndDate.Date - StartDate.Date).Days);
        public int RemainingDays => Math.Max(0, (EndDate.Date - DateTime.Today).Days);
        public int UsedPercent => Status != "Active"
            ? 0
            : Math.Clamp((int)Math.Round((DateTime.Now - StartDate).TotalDays / TotalDays * 100), 0, 100);
    }
}
