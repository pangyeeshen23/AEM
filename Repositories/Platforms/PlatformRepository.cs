using Microsoft.EntityFrameworkCore;
using Test.Database;
using Test.Database.Entities;

namespace Test.Repositories.Platforms
{
    public class PlatformRepository : IPlatformRepository
    {
        private readonly ApplicationDbContext _appContext;
        public PlatformRepository(ApplicationDbContext appContext)
        {
            _appContext = appContext;
        }
        public async Task<Platform> AddAsync(Platform platform)
        {
            await _appContext.AddAsync(platform);
            await _appContext.SaveChangesAsync();
            return platform;
        }

        public async Task<List<Platform>> GetAll()
        {
            return await _appContext.Platforms.Include(e => e.Wells).ToListAsync();
        }

        public async Task<Platform?> GetBy(string uniqueName)
        {
            return await _appContext.Platforms.Include(e => e.Wells).Where(e => e.UniqueName == uniqueName).FirstOrDefaultAsync();
        }

        public async Task<Platform> UpdateAsync(Platform platform)
        {
            _appContext.Platforms.Update(platform);
            await _appContext.SaveChangesAsync();
            return platform;
        }
    }
}
