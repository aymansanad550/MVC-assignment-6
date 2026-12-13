using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Membership>> GetAllWithDetailsAsync(CancellationToken ct = default)
            => await Set.AsNoTracking()
                        .Include(M => M.Member)
                        .Include(M => M.Plan)
                        .OrderByDescending(M => M.StartDate)
                        .ToListAsync(ct);

        public async Task<Membership?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
            => await Set.AsNoTracking()
                        .Include(M => M.Member)
                        .Include(M => M.Plan)
                        .FirstOrDefaultAsync(M => M.Id == id, ct);

        // The membership that has not ended yet: active now or starting later.
        public async Task<Membership?> GetLatestCurrentForMemberAsync(int memberId, CancellationToken ct = default)
            => await Set.AsNoTracking()
                        .Include(M => M.Plan)
                        .Where(M => M.MemberId == memberId && M.EndDate > DateTime.Now)
                        .OrderByDescending(M => M.EndDate)
                        .FirstOrDefaultAsync(ct);

        public async Task<IEnumerable<int>> GetMemberIdsWithCurrentMembershipAsync(CancellationToken ct = default)
            => await Set.AsNoTracking()
                        .Where(M => M.EndDate > DateTime.Now)
                        .Select(M => M.MemberId)
                        .Distinct()
                        .ToListAsync(ct);
    }
}
