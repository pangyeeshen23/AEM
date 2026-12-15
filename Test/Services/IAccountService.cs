namespace Test.Services
{
    public interface IAccountService
    {
        public Task<bool> Login(string username, string password);
        
        public Task RegisterAsync(string username, string password);
    }
}
