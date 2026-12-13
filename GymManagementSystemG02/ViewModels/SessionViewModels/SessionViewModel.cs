namespace GymManagementSystemG02.ViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Calculated, never stored: Upcoming / Ongoing / Completed
        public string Status { get; set; } = null!;

        public TimeSpan Duration => EndDate - StartDate;
        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    }
}
