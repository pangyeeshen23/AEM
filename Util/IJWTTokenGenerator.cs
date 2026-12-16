namespace Test.Util
{
    public interface IJWTTokenGenerator
    {
        public string GenerateToken(string username);
    }
}
