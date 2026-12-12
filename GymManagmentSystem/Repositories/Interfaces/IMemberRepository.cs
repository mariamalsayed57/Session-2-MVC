using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMemberRepository :IGenericRepository<Member>
    {
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id,DateTime now ,CancellationToken ct = default);
    }
}
