using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.MemberViewModels;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMemberAsync(ct);

            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email= m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(memberId,now, ct);
            if (member is null) return null;
            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateBirth = member.DateBirth.ToShortDateString(),
                Address = $"{member.Address.BuldingNumber} - {member.Address.Street} - {member.Address.City}",
                PlanName = member.memberShips.FirstOrDefault()?.Plan.Name,
                MembershipStartDate = member.memberShips.FirstOrDefault()?.StartDate.ToShortDateString(),
                MemberShipEndDate = member.memberShips.FirstOrDefault()?.EndDate.ToShortDateString(),
                MemberShipStatus = member.memberShips.FirstOrDefault()?.StartDate <= now ? "Active" : "UpComing"
            };
            return memberViewModel;
        }
    }
}
