using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymdbContext _gymdbContext;

        public MemberRepository(GymdbContext gymdbContext)
        {
            _gymdbContext = gymdbContext;
        }

        public async Task<int> AddASync(Member member, CancellationToken ct = default)
        {
            _gymdbContext.Members.Add(member);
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

        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default)
        => await _gymdbContext.Members.AsNoTracking().ToListAsync(ct);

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

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        => await _gymdbContext.SaveChangesAsync(ct);

    }
}
