using Test.Database.Entities;

namespace Test.Repositories.Wells
{
    public interface IWellRepository
    {
        public Task<List<Well>> AddRangeAsync(List<Well> well);
        public Task<List<Well>> UpdateRangeAsync(List<Well> well);
        public Task<List<Well>> DeleteRangeAsync(List<Well> well);

    }
}
