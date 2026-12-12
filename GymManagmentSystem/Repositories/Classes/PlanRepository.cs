using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan> , IPlanRepository 
    {

        public PlanRepository(GymdbContext dbcontext) : base(dbcontext)
        {

        }


        public async Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _gymdbContext.Plans.FindAsync([Id], ct);
        }

 
    }
}
