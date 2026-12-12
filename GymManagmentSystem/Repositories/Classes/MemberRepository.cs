using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
       
        public MemberRepository(GymdbContext gymdbContext):base(gymdbContext)
        {
            
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id, DateTime now, CancellationToken ct = default)
        {


            return await _gymdbContext.Members
                .AsNoTracking()
                .Include(m => m.memberShips
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.CreatedAt)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }


    }
}
