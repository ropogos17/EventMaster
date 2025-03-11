using EventMaster.Classes;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using Assert = NUnit.Framework.Assert;

namespace EventMaster.Tests.NUnit
{
    [TestFixture]
    public class PwdHasherNUnitTests
    {
        private PwdHasher _hasher;

        [SetUp]
        public void Setup()
        {
            _hasher = new PwdHasher();
        }

        [Test]
        public void HashPassword_GeneratesConsistentHash()
        {
            // Arrange
            var user = new User { Salt = "NUnitSalt" };
            var password = "TestPassword";

            // Act
            string hash1 = _hasher.HashPassword(user, password);
            string hash2 = _hasher.HashPassword(user, password);

            // Assert
            Assert.That(hash1, Is.EqualTo(hash2));
        }

        [TestCase("password1", "password1", PasswordVerificationResult.Success)]
        [TestCase("password1", "wrongpass", PasswordVerificationResult.Failed)]
        [TestCase("", "", PasswordVerificationResult.Success)]
        public void VerifyHashedPassword_TestCases(string originalPassword, string verifyPassword, PasswordVerificationResult expected)
        {
            // Arrange
            var user = new User { Salt = "NUnitTestCaseSalt" };
            string hashedPassword = _hasher.HashPassword(user, originalPassword);

            // Act
            var result = _hasher.VerifyHashedPassword(user, hashedPassword, verifyPassword);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        [TestCaseSource(typeof(PasswordTestCases))]
        public bool VerifyPassword_WithTestCaseSource(string password, string salt, string providedPassword)
        {
            // Arrange
            var user = new User { Salt = salt };
            string hashedPassword = _hasher.HashPassword(user, password);

            // Act
            var result = _hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);

            // Return whether verification succeeded
            return result == PasswordVerificationResult.Success;
        }

        [Test]
        public void HashPassword_NullSalt_GeneratesSalt()
        {
            // Arrange
            var user = new User { Salt = null };
            var password = "TestPassword";

            // Act
            _hasher.HashPassword(user, password);

            // Assert
            Assert.That(user.Salt, Is.Not.Null);
            Assert.That(user.Salt, Is.Not.Empty);
        }

        [TestCase("Password1")]
        [TestCase("Password2")]
        [TestCase("DifferentPassword")]
        [TestCase("")]
        public void HashPassword_VariousPasswords_ReturnsNonEmptyHash(string password)
        {
            // Arrange
            var user = new User { Salt = "CommonSalt" };

            // Act
            string hash = _hasher.HashPassword(user, password);

            // Assert
            Assert.That(hash, Is.Not.Null);
            Assert.That(hash, Is.Not.Empty);
        }

        [TearDown]
        public void Cleanup()
        {
            _hasher = null;
        }
    }

    // Test case source for more complex test data
    public class PasswordTestCases : IEnumerable
    {
        public IEnumerator GetEnumerator()
        {
            // Format: password, salt, provided password, expected result
            yield return new TestCaseData("correctPass", "Salt1", "correctPass").Returns(true);
            yield return new TestCaseData("correctPass", "Salt1", "wrongPass").Returns(false);
            yield return new TestCaseData("", "Salt1", "").Returns(true);
        }
    }
}