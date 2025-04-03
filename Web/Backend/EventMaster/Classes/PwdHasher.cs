using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace EventMaster.Classes
{
    /// <summary>
    /// Custom password hasher implementation that uses salted SHA-256 hashing.
    /// Provides methods for securely hashing and verifying passwords with per-user salt values.
    /// Implements the IPasswordHasher interface for integration with ASP.NET Identity.
    /// </summary>
    public class PwdHasher : IPasswordHasher<User>
    {
        /// <summary>
        /// Hashes a password with a random salt for secure storage.
        /// Generates a new salt if the user doesn't already have one assigned.
        /// </summary>
        /// <param name="user">User object to hash the password for</param>
        /// <param name="password">Password to hash</param>
        /// <returns>Hashed password</returns>
        public string HashPassword(User user, string password)
        {
            // Generate a random salt if one doesn't exist
            if (string.IsNullOrEmpty(user.Salt))
            {
                user.Salt = GenerateRandomSalt();
            }

            // Hash password with the user's salt
            return HashPasswordWithSalt(password, user.Salt);
        }

        /// <summary>
        /// Verifies a provided password against a previously hashed password.
        /// Uses the user's salt to hash the provided password and compares it with the stored hash.
        /// </summary>
        /// <param name="user">User object to verify the password for</param>
        /// <param name="hashedPassword">Hashed password to verify against</param>
        /// <param name="providedPassword">Password to verify</param>
        /// <returns>Success if verification passed, otherwise Failed</returns>
        public PasswordVerificationResult VerifyHashedPassword(User user, string hashedPassword, string providedPassword)
        {
            // Verify the password using the stored salt
            string hashedProvidedPassword = HashPasswordWithSalt(providedPassword, user.Salt);

            if (hashedPassword == hashedProvidedPassword)
            {
                return PasswordVerificationResult.Success;
            }

            return PasswordVerificationResult.Failed;
        }

        /// <summary>
        /// Generates a cryptographically secure random salt.
        /// Creates a 16-byte salt value encoded as a Base64 string.
        /// </summary>
        /// <returns>Generated salt as a Base64 string</returns>
        private string GenerateRandomSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        /// Hashes a password with a specific salt using SHA-256.
        /// Combines the password and salt, then applies the hash function.
        /// </summary>
        /// <param name="password">Password to hash</param>
        /// <param name="salt">Salt to hash the password with</param>
        /// <returns>Hashed password as a Base64 string</returns>
        private string HashPasswordWithSalt(string password, string salt)
        {
            // Convert the salted password to bytes
            byte[] saltedPasswordBytes = Encoding.UTF8.GetBytes(password + salt);

            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(saltedPasswordBytes);
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
