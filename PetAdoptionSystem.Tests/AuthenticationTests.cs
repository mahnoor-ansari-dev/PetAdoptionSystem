// Imports MSTest, which provides tools for writing and running unit tests.
using Microsoft.VisualStudio.TestTools.UnitTesting;
// Imports the main project so we can access the Authentication class.
using PetAdoptionSystem;

// Defines the namespace for the test project.
namespace PetAdoptionSystem.Tests
{
    [TestClass] // Marks this class as a test class.
    public sealed class AuthenticationTests
    {
        // Creates an Authentication object that can be used by both test methods.
        private Authentication authentication = new Authentication();

        [TestMethod] // Tests whether the login system accepts correct credentials.
        public void ValidateCredentials_ReturnsTrue_WhenCredentialsAreCorrect()
        {
            // ARRANGE: Prepare the correct username and password.
            string username = "user123";
            string password = "12345";

            // ACT: Pass the credentials to the validation method.
            bool result = authentication.ValidateCredentials(username, password);

            // ASSERT: Check that the method returns true.
            Assert.IsTrue(result);
        }

        [TestMethod] // Tests whether the login system rejects an incorrect password.
        public void ValidateCredentials_ReturnsFalse_WhenPasswordIsIncorrect()
        {
            // ARRANGE: Prepare the correct username but an incorrect password.
            string username = "user123";
            string password = "wrongpassword";

            // ACT: Pass the credentials to the validation method.
            bool result = authentication.ValidateCredentials(username, password);

            /// ASSERT: Check that the method returns false.
            Assert.IsFalse(result);
        }
    }
}