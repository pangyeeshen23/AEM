using Test.Database.Entities;

namespace Test.Services.Platforms
{
    public interface IPlatformService
    {
        public Task<Platform> Upsert(string uniqueName, decimal latitude, decimal longitude);
        public Task<List<Platform>> GetAll();
    }
}
