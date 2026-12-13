using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    // Member inherits every CRUD member from the generic repository and adds only what is Member specific
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default);    // Member + Memberships + Plan
        Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default);
        Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default);
    }
}
