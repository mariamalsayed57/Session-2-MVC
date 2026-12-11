using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberViewModels;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId , CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberForEditAsync(int memberId , CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int memberId , UpdateMemberViewModel model, CancellationToken ct = default);
    }
}
