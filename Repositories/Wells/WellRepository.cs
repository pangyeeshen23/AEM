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
        public async Task<List<Well>> AddRangeAsync(List<Well> well)
        {
            await _appContext.AddRangeAsync(well);
            await _appContext.SaveChangesAsync();
            return well;
        }

        public async Task<List<Well>> UpdateRangeAsync(List<Well> well)
        {
            _appContext.Wells.UpdateRange(well);
            await _appContext.SaveChangesAsync();
            return well;
        }

        public async Task<List<Well>> DeleteRangeAsync(List<Well> well)
        {
            _appContext.Wells.RemoveRange(well);
            await _appContext.SaveChangesAsync();
            return well;
        }
    }
}
