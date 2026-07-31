

using ContactManager.Application.Interfaces.Services;
using System.Security.Cryptography;

namespace ContactManager.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;

        public string HashPassword(string password)
        {
            using var algorithm = new Rfc2898DeriveBytes(
                password,
                SaltSize,
                Iterations,
                HashAlgorithmName.SHA256);

            var salt = algorithm.Salt;
            var key = algorithm.GetBytes(KeySize);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(key);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var parts = passwordHash.Split(".", 2);

            if(parts.Length != 2)
                return false;

            var salt = Convert.FromBase64String(parts[0]);
            var key = Convert.FromBase64String(parts[1]);

            using var algorithm = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256);

            var keyToCheck = algorithm.GetBytes(KeySize);

            return key.SequenceEqual(keyToCheck);
        }
    }
}
