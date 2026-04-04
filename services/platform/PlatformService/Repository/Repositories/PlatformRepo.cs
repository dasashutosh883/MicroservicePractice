using platformservice.Data;
using platformservice.Models;
using platformservice.Repository.Interface;
namespace platformservice.Repository.Repositories{
    public class PlatformRepo : IPlatformRepo{
        private readonly AppDbContext _context;
        public PlatformRepo(AppDbContext context){
            _context = context;
        }
        public bool SaveChanges(){
            return _context.SaveChanges() >= 0;
        }
        public IEnumerable<Platform> GetAllPlatforms(){
            return _context.Platforms.ToList();
        }
        public Platform? GetPlatformById(int id){
            return _context.Platforms.FirstOrDefault(p => p.Id == id);
        }
        public void CreatePlatform(Platform platform){
            if(platform == null){
                throw new ArgumentNullException(nameof(platform));
            }
            _context.Platforms.Add(platform);
        }
        public void DeletePlatform(int id){
            var platform = _context.Platforms.FirstOrDefault(p => p.Id == id);
            if(platform==null){
                throw new InvalidOperationException($"Platform with id {id} not found.");
            }
            _context.Platforms.Remove(platform);
        }
        public void UpdatePlatform(int id, Platform platform){
            var plat = _context.Platforms.FirstOrDefault(p => p.Id == id);
            if(platform==null){
                throw new InvalidOperationException($"Platform with id {id} not found.");
            }
            plat!.Name = platform.Name;
            plat.Publisher = platform.Publisher;
            plat.Cost = platform.Cost;
        }
    }
}
