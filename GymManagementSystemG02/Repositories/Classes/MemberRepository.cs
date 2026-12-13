using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().OrderBy(M => M.Name).ToListAsync(ct);

        // tracking = false for screens that only read (Details, Edit GET); true when the entity will be updated
        public async Task<Member?> GetByIdAsync(int id, bool tracking = false, CancellationToken ct = default)
        {
            var query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public async Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default)
            => await _dbContext.Members
                         .Include(M => M.Memberships)
                         .ThenInclude(MS => MS.Plan)
                         .FirstOrDefaultAsync(M => M.Id == id, ct);

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Update(member);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        // Every write ends here: if the database refuses, print the reason and report 0 rows affected
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default)
            => await _dbContext.Members.AnyAsync(M => M.Email == email && M.Id != exceptId, ct);

        public async Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default)
            => await _dbContext.Members.AnyAsync(M => M.Phone == phone && M.Id != exceptId, ct);
    }
}
