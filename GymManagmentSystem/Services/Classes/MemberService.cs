using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var member = _mapper.Map<Member>(model);

            try
            {
                await _memberRepository.AddASync(member);
                return true;
            }
            catch(DbUpdateException)
            {
                return false;
            }

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMemberAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository
                .GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(memberId, now, ct);
            if (member is null) return null;

            var membership = member.memberShips
                .OrderBy(m => m.StartDate)
                .FirstOrDefault();

            string? status = null;
            if (membership is not null)
            {
                if (membership.StartDate <= now && membership.EndDate >= now)
                    status = "Active";
                else if (membership.StartDate > now)
                    status = "Upcoming";
                else
                    status = "Expired";
            }

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            viewModel.MemberShipStatus = status;   

            return viewModel;
        }

        public async Task<UpdateMemberViewModel> GetMemberForEditAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(memberId,DateTime.UtcNow,ct);
            if (member is null) return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(memberId,DateTime.UtcNow, ct);

            if(member is null) return false;

            var result = _mapper.Map<Member>(model);

            try
            {
                await _memberRepository.UpdateAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }
    }
}