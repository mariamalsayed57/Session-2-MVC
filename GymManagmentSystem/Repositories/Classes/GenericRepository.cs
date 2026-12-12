using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseClass
    {
        protected readonly GymdbContext _gymdbContext;
        protected readonly DbSet<TEntity> _entities;
        public GenericRepository(GymdbContext gymdbContext)
        {
            _gymdbContext = gymdbContext;
            _entities = gymdbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _entities.Add(entity);

            try
            {
                return await _gymdbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _entities.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _entities.Remove(entity);
            try
            {
                return await _gymdbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<TEntity?> FirstOrDefaultAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate, bool tracking , CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _entities : _entities.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate , ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _entities.AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdatedAsync(CancellationToken ct = default)
        {
            try
            {
                return await _gymdbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
