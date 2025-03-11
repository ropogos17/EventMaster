using EventMaster.Classes;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Xunit;
using System;
using System.Threading.Tasks;

namespace EventMaster.Tests.Integration
{
    // Integration test class showing how the PwdHasher would integrate with other components
    public class PwdHasherIntegrationTests
    {
        [Fact]
        public async Task PwdHasher_IntegratesWithUserManager()
        {
            // Arrange
            var hasher = new PwdHasher();
            var mockUserStore = new MockUserStore();
            var userManager = new MockUserManager(mockUserStore, hasher);
            var testUser = new User { UserName = "testuser", Salt = "IntegrationSalt" };
            var password = "SecurePassword123!";

            // Act
            await userManager.CreateAsync(testUser, password);
            bool result = await userManager.CheckPasswordAsync(testUser, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void HashPassword_WithLongPassword_DoesNotThrowException()
        {
            // Arrange
            var hasher = new PwdHasher();
            var user = new User { Salt = "LongPasswordSalt" };
            var longPassword = new string('a', 10000); // Very long password

            // Act & Assert - should not throw
            var exception = Record.Exception(() => hasher.HashPassword(user, longPassword));
            Assert.Null(exception);
        }
    }

    // Mock classes to support integration tests
    public class MockUserManager
    {
        private readonly MockUserStore _store;
        private readonly IPasswordHasher<User> _passwordHasher;

        public MockUserManager(MockUserStore store, IPasswordHasher<User> passwordHasher)
        {
            _store = store;
            _passwordHasher = passwordHasher;
        }

        public Task<bool> CreateAsync(User user, string password)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            return Task.FromResult(_store.CreateAsync(user));
        }

        public Task<bool> CheckPasswordAsync(User user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return Task.FromResult(result == PasswordVerificationResult.Success);
        }
    }

    public class MockUserStore
    {
        public bool CreateAsync(User user)
        {
            // Mock implementation
            return true;
        }
    }
}