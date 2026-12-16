using Test.Database.Entities;
using Test.Repositories.Users;
using Microsoft.AspNetCore.Identity;
using Test.Util;

namespace Test.Services.Accounts
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJWTTokenGenerator _jwtTokenGenerator;

        public AccountService(IUserRepository userRepository, IJWTTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<string> Login(string username, string password)
        {
            User? user = await _userRepository.GetAsync(username);
            if (user == null) throw new InvalidOperationException("User not found");
            if (!Hasher.VerifyHash(username, password, user.PasswordHash))
            {
                throw new InvalidOperationException("Invalid password");
            }
            return _jwtTokenGenerator.GenerateToken(username);
        }

        public async Task Register(string username, string password)
        {
            User? existUser = await _userRepository.GetAsync(username);
            if(existUser != null) throw new InvalidOperationException("User already exists");    
            string hash = Hasher.Hash(username, password);
            User user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                PasswordHash = hash
            };
            await _userRepository.AddAsync(user);
        }
    }
}
