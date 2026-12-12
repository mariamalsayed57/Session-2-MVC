using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberShipViewModels;
using GymManagmentSystem.ViewModels.MemberViewModels;
using GymManagmentSystem.ViewModels.PlanViewModels;
using GymManagmentSystem.ViewModels.TraineerViewModels;

namespace GymManagmentSystem.Proflles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>();
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => src.Address == null
                        ? string.Empty
                        : $"{src.Address.BuldingNumber}, {src.Address.Street}, {src.Address.City}"))
                .ForMember(dest => dest.DateBirth, opt => opt.MapFrom(src => src.DateBirth.ToShortDateString()))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.memberShips.Select(m => m.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src => src.memberShips.Any() ? src.memberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MemberShipEndDate, opt => opt.MapFrom(src => src.memberShips.Any() ? src.memberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MemberShipStatus, opt => opt.MapFrom(src => src.memberShips.Any() ? src.memberShips.First().Status : null));

            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());

            CreateMap<CreateTraineerViewModel, Traineer>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender!.Value))
                .ForMember(dest => dest.Specialties,
                    opt => opt.MapFrom(src => src.Specialties!.Value))
                .ForMember(dest => dest.HireDate,
                    opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuldingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    }));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.DateBirth,
                    opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuldingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuldingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address ??= new Address();
                    dest.Address.BuldingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });

            MapMembership();   // نداء الميثود
        }

        private void MapMembership()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
                    src.StartDate > DateTime.UtcNow ? "Upcoming" :
                    src.EndDate > DateTime.UtcNow ? "Active" : "Expired"));
        }
    }
}