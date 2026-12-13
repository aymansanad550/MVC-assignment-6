using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
            => await Set.AsNoTracking().OrderBy(M => M.Name).ToListAsync(ct);

        public async Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default)
            => await Set.Include(M => M.Memberships)
                        .ThenInclude(MS => MS.Plan)
                        .FirstOrDefaultAsync(M => M.Id == id, ct);

        public async Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default)
            => await Set.AnyAsync(M => M.Email == email && M.Id != exceptId, ct);

        public async Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default)
            => await Set.AnyAsync(M => M.Phone == phone && M.Id != exceptId, ct);
    }
}
