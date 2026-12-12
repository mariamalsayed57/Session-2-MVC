using GymManagmentSystem.ViewModels.MemberShipViewModels;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetMembershipsAsync(CancellationToken ct = default);
    }
}
