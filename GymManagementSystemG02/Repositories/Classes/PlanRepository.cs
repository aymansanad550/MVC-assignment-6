using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        // Shortest plan first: the Plans page lists them by duration.
        public override async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
            => await Set.AsNoTracking().OrderBy(P => P.DurationDays).ToListAsync(ct);

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
            => await Set.FindAsync(new object[] { id }, ct);
    }
}
