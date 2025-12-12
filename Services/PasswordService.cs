using System.Security.Cryptography;

namespace MyWebApp.Services
{
    public static class PasswordService
    {
        public static void CreatePassword(string password, out byte[] hash, out byte[] salt)
        {
            using var rng = RandomNumberGenerator.Create();
            salt = new byte[16];
            rng.GetBytes(salt);
            using var derive = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            hash = derive.GetBytes(32);
        }

        public static bool Verify(string password, byte[] hash, byte[] salt)
        {
            using var derive = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var test = derive.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(test, hash);
        }
    }
}