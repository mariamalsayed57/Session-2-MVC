using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct);
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct = default);
    }
}
