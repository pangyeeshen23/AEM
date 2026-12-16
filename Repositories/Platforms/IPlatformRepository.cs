using Test.Database.Entities;

namespace Test.Repositories.Platforms
{
    public interface IPlatformRepository
    {
        public Task<List<Platform>> GetAll();
        public Task<Platform?> GetBy(string uniqueName);
        public Task<Platform> AddAsync(Platform platform);
        public Task<Platform> UpdateAsync(Platform platform);

    }
}
