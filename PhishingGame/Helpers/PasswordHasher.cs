using System;
using System.Security.Cryptography;

namespace PhishingGame.Helpers
{
    public static class PasswordHasher
    {
        public static string NewSalt()
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }
        public static string Hash(string password, string salt)
        {
            using (var k = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), 100000, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(k.GetBytes(32));
        }
    }
}
