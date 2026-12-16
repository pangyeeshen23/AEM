using Test.Database.Entities;
using Test.Dtos.Wells;

namespace Test.Services.Wells
{
    public interface IWellService
    {
        public Task Upsert(List<UpsertWellDto> wells, List<Well> existingWells, int platformId);
    }
}
