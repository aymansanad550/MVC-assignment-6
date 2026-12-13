using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllWithDetailsAsync(CancellationToken ct = default);
        Task<Membership?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
        Task<Membership?> GetLatestCurrentForMemberAsync(int memberId, CancellationToken ct = default);
        Task<IEnumerable<int>> GetMemberIdsWithCurrentMembershipAsync(CancellationToken ct = default);
    }
}
