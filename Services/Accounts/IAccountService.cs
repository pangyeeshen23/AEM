namespace Test.Services.Accounts
{
    public interface IAccountService
    {
        public Task<string> Login(string username, string password);
        
        public Task Register(string username, string password);
    }
}
