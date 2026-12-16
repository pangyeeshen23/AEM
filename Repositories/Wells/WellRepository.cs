using Microsoft.EntityFrameworkCore;
using Test.Database;
using Test.Database.Entities;

namespace Test.Repositories.Wells
{
    public class WellRepository : IWellRepository
    {
        private readonly ApplicationDbContext _appContext;
        public WellRepository(ApplicationDbContext appContext)
        {
            _appContext = appContext;
        }
        public async Task<Well> AddAsync(Well well)
        {
           await _appContext.AddAsync(well);
            return well;
        }

        public async Task<List<Well>> GetAll()
        {
            return await _appContext.Wells.ToListAsync();
        }

        public async Task<Well?> GetBy(string uniqueName)
        {
            return await _appContext.Wells.Where(e => e.UniqueName == uniqueName).FirstOrDefaultAsync();
        }

        public async Task<Well> UpdateAsync(Well well)
        {
            _appContext.Wells.Update(well);
            await _appContext.SaveChangesAsync();
            return well;
        }
    }
}
