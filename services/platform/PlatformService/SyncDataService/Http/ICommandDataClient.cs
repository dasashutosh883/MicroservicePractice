using platformservice.Dtos;
using PlatformService.Dtos;

namespace platformservice.SyncDataService.Http
{
    public interface ICommandDataClient
    {
        Task SendPlatformToCommand(PlatformReadDto platform);
    }
}       