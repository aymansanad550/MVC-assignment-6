using GymManagementSystemG02.Entities.Enums;

namespace GymManagementSystemG02.ViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public Specialties Specialties { get; set; }
        public string Gender { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;
        public string Address { get; set; } = null!;
        public DateTime HireDate { get; set; }
    }
}
