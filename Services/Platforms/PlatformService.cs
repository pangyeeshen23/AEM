using Test.Database.Entities;
using Test.Dtos.Platforms;
using Test.Dtos.Wells;
using Test.Repositories.Platforms;
using Test.Services.Wells;
using static Test.Dtos.Platforms.GetPlatformDummyDto;

namespace Test.Services.Platforms
{
    public class PlatformService : IPlatformService
    {
        private readonly IPlatformRepository _platformRepository;
        private readonly IWellService _wellService;

        public PlatformService(
            IPlatformRepository platformRepository,
            IWellService wellService
        )
        {
            _platformRepository = platformRepository;
            _wellService = wellService;
        }

        public async Task<Platform> Upsert(string uniqueName, decimal latitude, decimal longitude, List<WellDto> wells)
        {
            Platform? platform = await _platformRepository.GetBy(uniqueName);
            if (platform == null)
            {
                platform = new Platform
                {
                    UniqueName = uniqueName,
                    Latitude = latitude,
                    Longitude = longitude,
                    Wells = wells.Select(w => new Well
                    {
                        UniqueName = w.UniqueName,
                        Latitude = w.Latitude,
                        Longitude = w.Longitude
                    }).ToList()
                };
                platform = await _platformRepository.AddAsync(platform);
            }
            else
            {
                platform.Latitude = latitude;
                platform.Longitude = longitude;
                platform = await _platformRepository.UpdateAsync(platform);
                await _wellService.Upsert(wells, platform.Wells.ToList());
            }
            return platform;
        }

        public async Task<List<Platform>> GetPlatformsWellActual()
        {
            return await _platformRepository.GetAll();
        }

        public async Task<List<GetPlatformDummyDto>> GetPlatformsWellDummy()
        {
            var platforms = await _platformRepository.GetAll();
            return platforms.Select(p => new GetPlatformDummyDto
            {
                Id = p.Id,
                UniqueName = p.UniqueName,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                LastUpdateAt = p.UpdatedAt,
                Wells = p.Wells.Select(w => new GetWellDummyDto
                {
                    Id = w.Id,
                    UniqueName = w.UniqueName,
                    Latitude = w.Latitude,
                    Longitude = w.Longitude,
                    LastUpdateAt = w.UpdatedAt
                }).ToList()
            }).ToList();
        }
    }
}
