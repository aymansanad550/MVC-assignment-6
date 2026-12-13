using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
    }
}
