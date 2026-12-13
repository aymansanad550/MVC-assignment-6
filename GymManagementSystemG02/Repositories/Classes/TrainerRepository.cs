using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
            => await Set.AsNoTracking().OrderBy(T => T.Name).ToListAsync(ct);

        public async Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default)
            => await Set.AnyAsync(T => T.Email == email && T.Id != exceptId, ct);

        public async Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default)
            => await Set.AnyAsync(T => T.Phone == phone && T.Id != exceptId, ct);

        public async Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
            => await DbContext.Sessions.AnyAsync(S => S.TrainerId == trainerId, ct);
    }
}
