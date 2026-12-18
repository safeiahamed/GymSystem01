using AutoMapper;
using GymSystem.Entities;
using GymSystem.ViewModels.Member;
using GymSystem.ViewModels.MemberShip;
using GymSystem.ViewModels.Session;
using GymSystem.ViewModels.Trainer;

namespace GymSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            MemberShipMapping();
            SessionMapping();
        }
        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>().ForMember(D => D.Gender, opt => opt.MapFrom(s => s.Gender.ToString()));
            CreateMap<CreateMemberViewModel, Member>().ForMember(D => D.Address, opt => opt.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City,
            }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(s => s.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(s => s.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.City = S.City;
                    D.Address.Street = S.Street;
                });
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Specialties,opt => opt.MapFrom(s => s.Speciality.ToString()))
                .ForMember(D => D.Gender,opt => opt.MapFrom(s => s.Gender.ToString()))
                .ForMember(D => D.DateOfBirth,opt => opt.MapFrom(s => s.DateOfBirth.ToString()))
                .ForMember(D => D.Address,opt => opt.MapFrom(s =>$"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.City}"))
                .ForMember(D => D.HireDate,opt => opt.MapFrom(s => s.CreatedAt));

            CreateMap<CreateTrainerViewModel, Trainer>().ForMember(D => D.Address, opt => opt.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City,
            }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(s => s.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));
            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.City = S.City;
                    D.Address.Street = S.Street;

                });
        }

        private void MemberShipMapping()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));
            CreateMap<Member, MembersSelectListViewModel>();
            CreateMap<Plan, PlansSelectListViewModel>();
        }
        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name));
            CreateMap<SessionViewModel, Session>();
            CreateMap<Trainer,TrainerSelectViewModel>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();



        }
    }
}
