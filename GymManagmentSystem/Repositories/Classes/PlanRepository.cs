using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private GymdbContext _dbcontext;

        public PlanRepository(GymdbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync([Id], ct);
        }

        public async Task<int> UpdatedAsync(CancellationToken ct = default)
        {
            //_dbcontext.Plans.Update(plan);
            try
            {
                return await _dbcontext.SaveChangesAsync();

            }catch (DbUpdateException fail)
            {
                Console.WriteLine(fail);
                return 0;
            }
        }
    }
}
