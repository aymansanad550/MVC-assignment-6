namespace GymManagementSystemG02.Entities
{
    public class Plan : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
