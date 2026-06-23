using AutoMapper;
using TestCqrs.Dtos;
using TestCqrs.Entities;

namespace TestCqrs.Mapping
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<User , UserDto>().ReverseMap();
            CreateMap<ProfileEntity , ProfileDto>().ReverseMap();
        }
    }
}