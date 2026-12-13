using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    // Sessions need the trainer on every screen, so the specific repository extends the generic one.
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> AnyForTrainerInRangeAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId, CancellationToken ct = default);
    }
}
