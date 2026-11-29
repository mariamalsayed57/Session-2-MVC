using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberShipRepository : IMembershipRepository
    {
        private readonly GymdbContext _gymdbContext;
        public MemberShipRepository(GymdbContext gymdbContext)
        {
            _gymdbContext = gymdbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct = default)
        {
             return await _gymdbContext.MemberShips.AnyAsync(condition, ct);
        }

        
    }
}
