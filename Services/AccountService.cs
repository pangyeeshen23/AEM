using Test.Database.Entities;
using Test.Repositories.Users;

namespace Test.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;

        public AccountService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Login(string username, string password)
        {
            User user = await _userRepository.GetAsync(username);
            return user != null;
        }

        public async Task RegisterAsync(string username, string password)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                PasswordHash = password
            };
            await _userRepository.AddAsync(user);
        }
    }
}
