using Test.Database.Entities;

namespace Test.Services.Wells
{
    public interface IWellService
    {
        public Task<Well> Upsert(string uniqueName, decimal latitude, decimal longitude);
        public Task<List<Well>> GetAll();
    }
}
