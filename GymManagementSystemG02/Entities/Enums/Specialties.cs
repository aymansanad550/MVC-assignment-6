using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemG02.Entities.Enums
{
    // The order and the labels match the specialty list on the trainer forms.
    public enum Specialties
    {
        [Display(Name = "Strength Training")]
        StrengthTraining = 1,
        Yoga = 2,
        Pilates = 3,
        CrossFit = 4,
        Boxing = 5,
        Cardio = 6
    }
}
