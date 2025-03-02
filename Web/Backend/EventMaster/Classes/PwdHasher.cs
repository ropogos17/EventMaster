using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace EventMaster.Classes
{
    public class PwdHasher : IPasswordHasher<User>
    {
        /// <summary>
        ///     Hashes a password with a random salt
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
        ///     Verifies a password against a hashed password
        /// </summary>
        /// <param name="user">User object to verify the password for</param>
        /// <param name="hashedPassword">Hashed password to verify against</param>
        /// <param name="providedPassword">Password to verify</param>
        /// <returns>If the verification was successful</returns>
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
        ///     Generates a random salt for hashing passwords
        /// </summary>
        /// <returns>Generated salt</returns>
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
        ///    Hashes a password with a salt
        /// </summary>
        /// <param name="password">Password to hash</param>
        /// <param name="salt">Salt to hash the password with</param>
        /// <returns>Hashed password</returns>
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
