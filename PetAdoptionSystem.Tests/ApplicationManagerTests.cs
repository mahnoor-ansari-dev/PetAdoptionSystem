// Imports MSTest, which provides tools for writing and running unit tests.
using Microsoft.VisualStudio.TestTools.UnitTesting;
// Imports the main project so we can access the ApplicationManager class.
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{
    // Marks this class as a test class.
    // Sealed means this class cannot be inherited by another class.
    [TestClass]
    public sealed class ApplicationManagerTests
    {
        [TestMethod] // Tests whether GetRecentApplications returns an empty list when count is zero.
        public void GetRecentApplications_ReturnsEmptyList_WhenCountIsZero()
        {
            // ARRANGE: Create an ApplicationManager object.
            ApplicationManager manager = new ApplicationManager();

            // ACT: Call the method with a count of zero.
            var result = manager.GetRecentApplications(0);

            // ASSERT: Check that the returned list is not null.
            Assert.IsNotNull(result);

            // Check that the returned list contains zero applications.
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod] // Tests whether SubmitApplication rejects a null application.
        public void SubmitApplication_ReturnsFalse_WhenApplicationIsNull()
        {
            // ARRANGE: Create an ApplicationManager object.
            ApplicationManager manager = new ApplicationManager();

            // ACT: Call SubmitApplication with null instead of an application object.
            // The ! operator suppresses the compiler's nullable warning.
            bool result = manager.SubmitApplication(null!);

            // ASSERT: Check that the method returns false.
            Assert.IsFalse(result);
        }
    }
}