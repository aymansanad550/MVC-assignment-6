using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    // Plans are one of the entities covered by the generic repository; this one only adds
    // the ordering the Plans page needs.
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
    }
}
