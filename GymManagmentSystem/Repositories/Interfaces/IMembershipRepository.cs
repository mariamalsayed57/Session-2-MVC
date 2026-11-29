using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct);
    }
}
