using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    // Trainer inherits every CRUD member from the generic repository and adds only what is Trainer specific
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default);
        Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
