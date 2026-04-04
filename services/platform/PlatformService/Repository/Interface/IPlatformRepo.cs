using platformservice.Models;
using System.Collections.Generic;
namespace platformservice.Repository.Interface
{
    public interface IPlatformRepo
    {
        bool SaveChanges();

        IEnumerable<Platform> GetAllPlatforms();
        Platform? GetPlatformById(int id);
        void CreatePlatform(Platform platform);
        void DeletePlatform(int id);    
        void UpdatePlatform(int id, Platform platform);
    }
}