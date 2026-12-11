using Microsoft.VisualStudio.TestTools.UnitTesting;
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{
    [TestClass]
    public sealed class ApplicationManagerTests
    {
        [TestMethod]
        public void GetRecentApplications_ReturnsEmptyList_WhenCountIsZero()
        {
            // Arrange
            ApplicationManager manager = new ApplicationManager();

            // Act
            var result = manager.GetRecentApplications(0);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void SubmitApplication_ReturnsFalse_WhenApplicationIsNull()
        {
            // Arrange
            ApplicationManager manager = new ApplicationManager();

            // Act
            bool result = manager.SubmitApplication(null!);

            // Assert
            Assert.IsFalse(result);
        }
    }
}