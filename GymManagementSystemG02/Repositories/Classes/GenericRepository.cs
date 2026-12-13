using System.Linq.Expressions;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity<int>
    {
        protected readonly GymDbContext DbContext;
        protected readonly DbSet<TEntity> Set;

        public GenericRepository(GymDbContext dbContext)
        {
            DbContext = dbContext;
            Set = dbContext.Set<TEntity>();
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await Set.AsNoTracking().ToListAsync(ct);

        public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
            => await Set.FindAsync(new object[] { id }, ct);

        public virtual async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await Set.AddAsync(entity, ct);
            return await DbContext.SaveChangesAsync(ct);
        }

        public virtual async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Update(entity);
            return await DbContext.SaveChangesAsync(ct);
        }

        public virtual async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Remove(entity);
            return await DbContext.SaveChangesAsync(ct);
        }

        public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
            => await Set.AnyAsync(predicate, ct);
    }
}
