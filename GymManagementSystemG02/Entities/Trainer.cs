using GymManagementSystemG02.Entities.Enums;

namespace GymManagementSystemG02.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
