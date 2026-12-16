using Test.Database.Entities;

namespace Test.Repositories.Wells
{
    public interface IWellRepository
    {
        public Task<List<Well>> GetAll();
        public Task<Well?> GetBy(string uniqueName);
        public Task<Well> AddAsync(Well well);
        public Task<Well> UpdateAsync(Well well);

    }
}
