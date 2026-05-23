using platformservice.Dtos;
using platformservice.Models;

namespace platformservice.Profiles
{
    public class PlatformProfile : AutoMapper.Profile
    {
        public PlatformProfile()
        {
            //source -> target
            CreateMap<Platform, PlatformReadDto>();
            CreateMap<PlatformCreateDto, Platform>();
            CreateMap<Platform, PlatformPublishedDto>()
                .ForMember(dest => dest.Event, opt => opt.MapFrom(src => "Platform_Published"));
        }
    }
}