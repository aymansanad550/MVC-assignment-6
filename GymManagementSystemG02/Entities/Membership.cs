using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystemG02.Entities
{
    public class Membership : BaseEntity<int>
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";   // spec: Active if EndDate > Now, else Expired (body not fully visible in frames)
    }
}
