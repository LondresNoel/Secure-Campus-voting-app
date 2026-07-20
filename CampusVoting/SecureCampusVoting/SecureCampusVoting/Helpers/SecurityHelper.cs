using System;
using System.Security.Cryptography;
using System.Text;

namespace SecureCampusVoting.Helpers
{
    public static class SecurityHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string CreatePasswordHash(string password)
        {
            byte[] salt = new byte[SaltSize];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = GetPbkdf2Hash(password, salt, Iterations);

            return "PBKDF2-SHA256$" +
                   Iterations + "$" +
                   Convert.ToBase64String(salt) + "$" +
                   Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            if (storedHash.StartsWith("PBKDF2-SHA256$"))
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 4)
                {
                    return false;
                }

                int iterations = Convert.ToInt32(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] savedHash = Convert.FromBase64String(parts[3]);

                byte[] enteredHash = GetPbkdf2Hash(password, salt, iterations);

                return FixedTimeEquals(savedHash, enteredHash);
            }

            // Backward compatibility for old SHA-256 passwords
            string oldSha256Hash = ComputeSha256Hash(password);
            return string.Equals(oldSha256Hash, storedHash, StringComparison.OrdinalIgnoreCase);
        }

        public static bool NeedsPasswordRehash(string storedHash)
        {
            return string.IsNullOrWhiteSpace(storedHash) ||
                   !storedHash.StartsWith("PBKDF2-SHA256$");
        }

        private static byte[] GetPbkdf2Hash(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int result = 0;

            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }

            return result == 0;
        }

        // Keep this because your system still uses SHA-256 for vote_hash.
        public static string ComputeSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}