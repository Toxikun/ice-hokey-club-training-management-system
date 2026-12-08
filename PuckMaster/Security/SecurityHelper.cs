using System;
using System.Security.Cryptography;
using System.Text;

namespace PuckMaster.Security
{
    /// <summary>
    /// Provides SHA-256 password hashing and verification compatible with SQL Server HASHBYTES('SHA2_256', ...).
    /// </summary>
    public static class SecurityHelper
    {
        public static string HashPassword(string plainText)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainText ?? string.Empty);
                byte[] hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool VerifyPassword(string plainText, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
                return false;

            string computed = HashPassword(plainText);
            return string.Equals(computed, storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
