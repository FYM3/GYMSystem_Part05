using AutoMapper;
using AutoMapper.Execution;
using GYMSystem_Part05.Entites;
using GYMSystem_Part05.ViewModels.Member;
using GYMSystem_Part05.ViewModels.Trainers;
using Member = GYMSystem_Part05.Entites.Member;


namespace GYMSystem_Part05.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Entites.Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                }));

            CreateMap<Member, EditMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));


            CreateMap<EditMemberViewModel, Member>()
                .ForMember(N => N.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address = new Entites.Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    };

                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address == null
                        ? string.Empty : $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .IncludeBase<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specailty.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address == null
                ? string.Empty : $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Entites.Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
        }
    }
}
