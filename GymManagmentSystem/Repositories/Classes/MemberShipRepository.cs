using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymdbContext _gymdbContext;
        public MemberShipRepository(GymdbContext gymdbContext)
        {
           _gymdbContext = gymdbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct)
        {
            return await _gymdbContext.MemberShips.AnyAsync(condition, ct);
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct = default)
        {
            return await _gymdbContext.MemberShips.AsNoTracking()
               .Include(m => m.Member)
               .Include(m => m.Plan)
               .OrderBy(m => m.StartDate)
               .ToListAsync(ct);
        }
    }
}
