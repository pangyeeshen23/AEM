using Test.Database.Entities;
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

        public async Task<Well> Upsert(string uniqueName, decimal latitude, decimal longitude)
        {
            Well? well = await _wellRepository.GetBy(uniqueName);
            if (well == null)
            {
                well = new Well
                {
                    UniqueName = uniqueName,
                    Latitude = latitude,
                    Longitude = longitude
                };
                well = await _wellRepository.AddAsync(well);
            }
            else
            {
                well.Latitude = latitude;
                well.Longitude = longitude;
                well = await _wellRepository.UpdateAsync(well);
            }
            return well;
        }

        public async Task<List<Well>> GetAll()
        {
            return await _wellRepository.GetAll();
        }
    }
}
