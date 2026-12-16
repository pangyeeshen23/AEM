using Test.Database.Entities;
using Test.Repositories.Platforms;

namespace Test.Services.Platforms
{
    public class PlatformService : IPlatformService
    {
        private readonly IPlatformRepository _platformRepository;

        public PlatformService(
            IPlatformRepository platformRepository
        )
        {
            _platformRepository = platformRepository;
        }

        public async Task<Platform> Upsert(string uniqueName, decimal latitude, decimal longitude)
        {
            Platform? platform = await _platformRepository.GetBy(uniqueName);
            if (platform == null)
            {
                platform = new Platform
                {
                    UniqueName = uniqueName,
                    Latitude = latitude,
                    Longitude = longitude
                };
                platform = await _platformRepository.AddAsync(platform);
            }
            else
            {
                platform.Latitude = latitude;
                platform.Longitude = longitude;
                platform = await _platformRepository.UpdateAsync(platform);
            }
            return platform;
        }

        public async Task<List<Platform>> GetAll()
        {
            return await _platformRepository.GetAll();
        }
    }
}
