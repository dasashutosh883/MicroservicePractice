using AutoMapper;
using CommandService.Dtos;
using CommandService.Models;
namespace CommandService.profiles
{
    public class CommandProfile : Profile
    {
        public CommandProfile()
        {
            //source -> target
            CreateMap<Platform, PlatformReadDto>();
            CreateMap<Command, CommandReadDto>();
            CreateMap<CommandCreateDto, Command>();
        }
    }
}