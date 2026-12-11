using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id,DateTime now ,CancellationToken ct = default);
        Task<int> AddASync(Member member, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
