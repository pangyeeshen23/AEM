using Test.Database.Entities;
using Test.Dtos.Wells;
using Test.Repositories.Platforms;
using Test.Repositories.Wells;

namespace Test.Services.Wells
{
    public class WellService : IWellService
    {
        private readonly IWellRepository _wellRepository;

        public WellService(
            IWellRepository wellRepository
        )
        {
            _wellRepository = wellRepository;
        }

        public async Task Upsert(List<UpsertWellDto> wells, List<Well> existingWells, int platformId)
        {
            List<Well> updatedWells = new List<Well>();
            List<Well> newWells = new List<Well>();
            foreach (var wellDto in wells)
            {
                var existingWell = existingWells.FirstOrDefault(w => w.UniqueName == wellDto.UniqueName);
                if (existingWell != null)
                {
                    existingWell.Latitude = wellDto.Latitude;
                    existingWell.Longitude = wellDto.Longitude;
                    existingWell.UpdatedAt = DateTime.UtcNow;
                    updatedWells.Add(existingWell);
                }
                else
                {
                    var newWell = new Well
                    {
                        UniqueName = wellDto.UniqueName,
                        Latitude = wellDto.Latitude,
                        Longitude = wellDto.Longitude,
                        PlatformId = platformId
                    };
                    newWells.Add(newWell);
                }
            }
            await _wellRepository.AddRangeAsync(newWells);
            await _wellRepository.UpdateRangeAsync(updatedWells);
        }
    }
}
