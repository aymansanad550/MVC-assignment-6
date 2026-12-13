using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default);
        Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
