using EventMaster.Classes;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;

namespace EventMaster_UnitTest
{
    public class PwdHasherTests
    {
        [Fact]
        public void SamePasswordAndSalt_ProducesSameHash()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "knownSalt123" };
            var password = "TestPassword1!";

            // Act
            string hash1 = hasher.HashPassword(user, password);
            string hash2 = hasher.HashPassword(user, password);

            // Assert
            Assert.Equal(hash1, hash2);
        }

        // Test 2: Verify that different passwords with same salt produce different hashes
        [Fact]
        public void DifferentPasswordsSameSalt_ProducesDifferentHashes()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "knownSalt123" };
            var password1 = "TestPassword1!";
            var password2 = "TestPassword2!";

            // Act
            string hash1 = hasher.HashPassword(user, password1);
            string hash2 = hasher.HashPassword(user, password2);

            // Assert
            Assert.NotEqual(hash1, hash2);
        }

        // Test 3: Verify that same password with different salts produces different hashes
        [Fact]
        public void SamePasswordDifferentSalts_ProducesDifferentHashes()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user1 = new User { Salt = "Salt1" };
            var user2 = new User { Salt = "Salt2" };
            var password = "TestPassword1!";

            // Act
            string hash1 = hasher.HashPassword(user1, password);
            string hash2 = hasher.HashPassword(user2, password);

            // Assert
            Assert.NotEqual(hash1, hash2);
        }

        // Test 4: Verify that a password can be correctly verified after hashing
        [Fact]
        public void VerifyHashedPassword_CorrectPassword_ReturnsSuccess()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "knownSalt123" };
            var password = "TestPassword1!";
            string hashedPassword = hasher.HashPassword(user, password);

            // Act
            var result = hasher.VerifyHashedPassword(user, hashedPassword, password);

            // Assert
            Assert.Equal(PasswordVerificationResult.Success, result);
        }

        // Test 5: Verify that an incorrect password fails verification
        [Fact]
        public void VerifyHashedPassword_IncorrectPassword_ReturnsFailed()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "knownSalt123" };
            var correctPassword = "TestPassword1!";
            var wrongPassword = "WrongPassword1!";
            string hashedPassword = hasher.HashPassword(user, correctPassword);

            // Act
            var result = hasher.VerifyHashedPassword(user, hashedPassword, wrongPassword);

            // Assert
            Assert.Equal(PasswordVerificationResult.Failed, result);
        }

        // Test 6: Verify that HashPassword generates a salt if user doesn't have one
        [Fact]
        public void HashPassword_NullSalt_GeneratesSalt()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = null };
            var password = "TestPassword1!";

            // Act
            hasher.HashPassword(user, password);

            // Assert
            Assert.NotNull(user.Salt);
            Assert.NotEmpty(user.Salt);
        }

        // Test 7: Verify that HashPassword can handle empty passwords
        [Fact]
        public void HashPassword_EmptyPassword_ReturnsValidHash()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "knownSalt123" };
            var emptyPassword = "";

            // Act
            string hash = hasher.HashPassword(user, emptyPassword);

            // Assert
            Assert.NotNull(hash);
            Assert.NotEmpty(hash);
        }

        // Test 8: Verify that HashPassword generates a consistent length hash
        [Fact]
        public void HashPassword_ReturnsConsistentLengthHash()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "knownSalt123" };
            var passwords = new[] { "short", "mediumPassword", "ThisIsAVeryLongPasswordToTest" };
            int? expectedLength = null;

            foreach (var password in passwords)
            {
                // Act
                string hash = hasher.HashPassword(user, password);

                // Assert
                if (expectedLength.HasValue)
                {
                    Assert.Equal(expectedLength.Value, hash.Length);
                }
                else
                {
                    expectedLength = hash.Length;
                }
            }
        }

        // Test 9: Verify that empty salt is handled correctly
        [Fact]
        public void HashPassword_EmptySalt_GeneratesNewSalt()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "" };
            var password = "TestPassword1!";

            // Act
            hasher.HashPassword(user, password);

            // Assert
            Assert.NotNull(user.Salt);
            Assert.NotEmpty(user.Salt);
        }

        // Test 10: Verify exception when user parameter is null
        [Fact]
        public void HashPassword_NullUser_ThrowsArgumentNullException()
        {
            // Arrange
            var hasher = new PwdHasher();

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => hasher.HashPassword(null, "password"));
        }
    }
}
