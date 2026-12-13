using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, bool tracking = false, CancellationToken ct = default);   // Member only
        Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default);    // Member + Memberships + Plan
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<int> UpdateAsync(Member member, CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
        Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default);
        Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default);
    }
}
