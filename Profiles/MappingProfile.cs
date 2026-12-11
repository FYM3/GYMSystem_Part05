using AutoMapper;
using AutoMapper.Execution;
using GYMSystem_Part05.ViewModels.Member;
using Member = GYMSystem_Part05.Entites.Member;


namespace GYMSystem_Part05.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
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
        }
    }
}
