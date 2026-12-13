using AutoMapper;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        // null -> the plan does not exist, or it can't be edited right now
        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

            if (plan is null || !plan.IsActive)
                return null;

            if (await HasCurrentMembershipsAsync(planId, ct))
                return null;

            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMembershipsAsync(id, ct))
                return false;

            _mapper.Map(updatedPlan, plan);          // copy onto the loaded plan, Name is ignored
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(plan, ct) > 0;
        }

        // Activate / Deactivate: a plan with current memberships can't be deactivated
        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null)
                return false;

            if (plan.IsActive && await HasCurrentMembershipsAsync(id, ct))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(plan, ct) > 0;
        }

        // A membership that has not ended yet is either active or upcoming
        private async Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
            => await _membershipRepository.AnyAsync(M => M.PlanId == planId && M.EndDate > DateTime.Now, ct);
    }
}
