using EventMaster.Classes;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventMaster_UnitTest
{
    public class PwdHasherXUnitTests
    {
        [Theory]
        [InlineData("password123", "password123", PasswordVerificationResult.Success)]
        [InlineData("password123", "password124", PasswordVerificationResult.Failed)]
        [InlineData("Complex!@#$%^&*", "Complex!@#$%^&*", PasswordVerificationResult.Success)]
        [InlineData("", "", PasswordVerificationResult.Success)]
        public void VerifyHashedPassword_VariousInputs(string originalPassword, string verificationPassword, PasswordVerificationResult expected)
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "TestSalt123" };
            string hashedPassword = hasher.HashPassword(user, originalPassword);

            // Act
            var result = hasher.VerifyHashedPassword(user, hashedPassword, verificationPassword);

            // Assert
            Assert.Equal(expected, result);
        }

        // Theory with MemberData for complex test data
        [Theory]
        [MemberData(nameof(PasswordTestData))]
        public void HashPassword_WithDifferentSalts_ProducesExpectedBehavior(string salt1, string salt2, string password, bool shouldBeEqual)
        {
            // Arrange
            var hasher = new PwdHasher();
            var user1 = new User { Salt = salt1 };
            var user2 = new User { Salt = salt2 };

            // Act
            string hash1 = hasher.HashPassword(user1, password);
            string hash2 = hasher.HashPassword(user2, password);

            // Assert
            if (shouldBeEqual)
                Assert.Equal(hash1, hash2);
            else
                Assert.NotEqual(hash1, hash2);
        }

        // Data source for MemberData
        public static IEnumerable<object[]> PasswordTestData()
        {
            // Format: salt1, salt2, password, shouldBeEqual
            yield return new object[] { "Salt1", "DifferentSalt", "TestPassword", false };
            yield return new object[] { "Salt2", "Salt3", "CommonPassword", false };
            yield return new object[] { "SameSalt", "SameSalt", "TestPassword", true };
        }

        // Class fixture for shared context between tests
        public class PwdHasherFixtureTests : IClassFixture<PwdHasherTestFixture>
        {
            private readonly PwdHasherTestFixture _fixture;

            public PwdHasherFixtureTests(PwdHasherTestFixture fixture)
            {
                _fixture = fixture;
            }

            [Fact]
            public void HashPassword_WithFixtureUser_WorksCorrectly()
            {
                // Arrange
                var password = "TestPassword";

                // Act
                string hash = _fixture.Hasher.HashPassword(_fixture.TestUser, password);

                // Assert
                Assert.NotNull(hash);
                Assert.NotEmpty(hash);
            }
        }
    }

    // Test fixture for sharing setup between tests
    public class PwdHasherTestFixture : IDisposable
    {
        public PwdHasher Hasher { get; }
        public User TestUser { get; }

        public PwdHasherTestFixture()
        {
            Hasher = new PwdHasher();
            TestUser = new User { Salt = "FixtureSalt" };
        }

        public void Dispose()
        {
            // Cleanup code if needed
        }
    }
}
