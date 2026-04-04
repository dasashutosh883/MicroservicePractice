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
        }
    }
}