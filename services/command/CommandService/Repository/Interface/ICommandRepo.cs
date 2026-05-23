using CommandService.Models;

namespace commandservice.Repository.Interface
{
    public interface ICommandRepo
    {
        bool SaveChanges();
        
        //platform
        IEnumerable<Platform> GetAllPlatform();
        void CreatePlatform(Platform platform);
        bool PlatformExist(int platformId);

        //command
        IEnumerable<Command> GetCommandsForPlatform(int platformId);
        Command? GetCommand(int platformId, int commandId);
        void CreateCommand(int platformId, Command command);
    }
}