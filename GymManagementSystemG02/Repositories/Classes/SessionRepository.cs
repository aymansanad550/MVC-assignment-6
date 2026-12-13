using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
            => await Set.AsNoTracking()
                        .Include(S => S.Trainer)
                        .OrderBy(S => S.StartDate)
                        .ToListAsync(ct);

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
            => await Set.AsNoTracking()
                        .Include(S => S.Trainer)
                        .FirstOrDefaultAsync(S => S.Id == id, ct);

        public async Task<bool> AnyForTrainerInRangeAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId, CancellationToken ct = default)
            => await Set.AnyAsync(S => S.TrainerId == trainerId
                                       && S.Id != excludeSessionId
                                       && S.StartDate < end
                                       && start < S.EndDate, ct);
    }
}
