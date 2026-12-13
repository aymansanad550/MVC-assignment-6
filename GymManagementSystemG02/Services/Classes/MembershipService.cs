using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMemberRepository memberRepository, IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllWithDetailsAsync(ct);

            return memberships.Select(M => new MembershipViewModel
            {
                Id = M.Id,
                MemberName = M.Member?.Name ?? string.Empty,
                PlanName = M.Plan?.Name ?? string.Empty,
                StartDate = M.StartDate,
                EndDate = M.EndDate,
                Status = GetStatus(M.StartDate, M.EndDate)
            }).ToList();
        }

        // Only members without a current membership can be put on a plan
        public async Task<IEnumerable<Member>> GetMembersWithoutCurrentMembershipAsync(CancellationToken ct = default)
        {
            var busyIds = (await _membershipRepository.GetMemberIdsWithCurrentMembershipAsync(ct)).ToHashSet();
            var members = await _memberRepository.GetAllAsync(ct);

            return members.Where(M => !busyIds.Contains(M.Id)).OrderBy(M => M.Name).ToList();
        }

        public async Task<IEnumerable<Plan>> GetActivePlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return plans.Where(P => P.IsActive).ToList();
        }

        public async Task<string?> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            // 1) the member must exist
            var member = await _memberRepository.GetByIdAsync(model.MemberId, ct: ct);
            if (member is null)
                return "Choose a member that exists.";

            // 2) the plan must exist and still be on sale
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return "Choose an active plan.";

            // 3) no past start date: empty means today
            var start = (model.StartDate ?? DateTime.Today).Date;
            if (start < DateTime.Today)
                return "Start date can't be in the past.";

            // 4) queue, don't overlap: a new membership starts when the latest one ends
            var current = await _membershipRepository.GetLatestCurrentForMemberAsync(model.MemberId, ct);
            if (current is not null && current.EndDate.Date > start)
                start = current.EndDate.Date;

            // 5) the server calculates the end date
            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = start,
                EndDate = start.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0 ? null : "Could not save the membership. Please try again.";
        }

        // Cancel = end it now. A membership that never started is removed; an active one keeps its row as history.
        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.GetByIdAsync(id, ct);

            if (membership is null || membership.EndDate <= DateTime.Now)
                return false;

            if (membership.StartDate > DateTime.Now)
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;

            membership.EndDate = DateTime.Now;
            membership.UpdatedAt = DateTime.Now;

            return await _membershipRepository.UpdateAsync(membership, ct) > 0;
        }

        private static string GetStatus(DateTime start, DateTime end)
        {
            var now = DateTime.Now;
            if (end <= now) return "Expired";
            return start > now ? "Upcoming" : "Active";
        }
    }
}
