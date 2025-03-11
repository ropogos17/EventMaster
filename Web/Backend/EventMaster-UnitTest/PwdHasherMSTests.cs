using EventMaster.Classes;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace EventMaster.Tests.MSTest
{
    [TestClass]
    public class PwdHasherMSTests
    {
        private PwdHasher _hasher;
        private User _testUser;

        [TestInitialize]
        public void Setup()
        {
            _hasher = new PwdHasher();
            _testUser = new User { Salt = "MSTestSalt" };
        }

        [TestMethod]
        public void HashPassword_ReturnsValidHash()
        {
            // Arrange
            var password = "TestPassword";

            // Act
            string hash = _hasher.HashPassword(_testUser, password);

            // Assert
            Assert.IsNotNull(hash);
            Assert.IsTrue(hash.Length > 0);
        }

        [TestMethod]
        [DataRow("SimplePass", "SimplePass", true)]
        [DataRow("SimplePass", "WrongPass", false)]
        [DataRow("", "", true)]
        public void VerifyHashedPassword_VariousInputs(string originalPassword, string verifyPassword, bool shouldSucceed)
        {
            // Arrange
            string hashedPassword = _hasher.HashPassword(_testUser, originalPassword);
            var expectedResult = shouldSucceed ? 
                PasswordVerificationResult.Success : 
                PasswordVerificationResult.Failed;

            // Act
            var result = _hasher.VerifyHashedPassword(_testUser, hashedPassword, verifyPassword);

            // Assert
            Assert.AreEqual(expectedResult, result);
        }
        
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void HashPassword_NullUser_ThrowsException()
        {
            // Act - should throw exception
            _hasher.HashPassword(null, "password");
        }

        [TestMethod]
        public void HashPassword_EmptySalt_GeneratesSalt()
        {
            // Arrange
            var user = new User { Salt = "" };
            var password = "TestPassword";

            // Act
            _hasher.HashPassword(user, password);

            // Assert
            Assert.IsNotNull(user.Salt);
            Assert.AreNotEqual("", user.Salt);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _hasher = null;
            _testUser = null;
        }
    }
}