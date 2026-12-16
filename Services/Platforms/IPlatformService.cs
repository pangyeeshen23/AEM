using Test.Database.Entities;
using Test.Dtos.Platforms;
using Test.Dtos.Wells;

namespace Test.Services.Platforms
{
    public interface IPlatformService
    {
        public Task<Platform> Upsert(string uniqueName, decimal latitude, decimal longitude, List<UpsertWellDto> wells);
        public Task<List<GetPlatformActualDto>> GetPlatformsWellActual();
        public Task<List<GetPlatformDummyDto>> GetPlatformsWellDummy();
    }
}
