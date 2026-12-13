using GymManagementSystemG02.Entities;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<Member>> GetMembersWithoutCurrentMembershipAsync(CancellationToken ct = default);
        Task<IEnumerable<Plan>> GetActivePlansAsync(CancellationToken ct = default);

        // null means saved; anything else is the message shown to the user
        Task<string?> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);
    }
}
