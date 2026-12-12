using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.MemberShipViewModels;
using System.Linq.Expressions;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShipRepository membershipRepository , IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public IMapper Mapper { get; }

        public async Task<IEnumerable<MemberShipViewModel>> GetMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct);

            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }
    }
}
