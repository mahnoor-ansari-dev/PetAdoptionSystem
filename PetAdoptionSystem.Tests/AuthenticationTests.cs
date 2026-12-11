using Microsoft.VisualStudio.TestTools.UnitTesting;
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{
    [TestClass]
    public sealed class AuthenticationTests
    {
        private Authentication authentication = new Authentication();

        [TestMethod]
        public void ValidateCredentials_ReturnsTrue_WhenCredentialsAreCorrect()
        {
            // Arrange
            string username = "user123";
            string password = "12345";

            // Act
            bool result = authentication.ValidateCredentials(username, password);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateCredentials_ReturnsFalse_WhenPasswordIsIncorrect()
        {
            // Arrange
            string username = "user123";
            string password = "wrongpassword";

            // Act
            bool result = authentication.ValidateCredentials(username, password);

            // Assert
            Assert.IsFalse(result);
        }
    }
}