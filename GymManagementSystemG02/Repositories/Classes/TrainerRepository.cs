using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Trainers.AsNoTracking().OrderBy(T => T.Name).ToListAsync(ct);

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Trainers.FindAsync(new object[] { id }, ct);

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Update(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default)
            => await _dbContext.Trainers.AnyAsync(T => T.Email == email && T.Id != exceptId, ct);

        public async Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default)
            => await _dbContext.Trainers.AnyAsync(T => T.Phone == phone && T.Id != exceptId, ct);

        public async Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
            => await _dbContext.Sessions.AnyAsync(S => S.TrainerId == trainerId, ct);
    }
}
