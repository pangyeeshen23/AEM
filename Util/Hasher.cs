using Microsoft.AspNetCore.Identity;

namespace Test.Util
{
    public class Hasher
    {
        public static string Hash(string username, string input)
        {
            PasswordHasher<string> hasher = new PasswordHasher<string>();
            return hasher.HashPassword(username, input);
        }

        public static bool VerifyHash(string username, string input, string hash)
        {
            PasswordHasher<string> hasher = new PasswordHasher<string>();
            var result = hasher.VerifyHashedPassword(username, hash, input);
            return result == PasswordVerificationResult.Success;
        }
    }
}
