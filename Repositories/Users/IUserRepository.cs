using Test.Database.Entities;

namespace Test.Repositories.Users
{
    public interface IUserRepository
    {
        public Task<User?> GetAsync(string username);
        public Task<User> AddAsync(User user);
    }
}
