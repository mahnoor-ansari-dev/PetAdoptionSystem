using Microsoft.VisualStudio.TestTools.UnitTesting;
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{
    [TestClass]
    public class AdoptionApplicationTests
    {
        [TestMethod]
        public void UpdateApplicationStatus_UpdatesStatusCorrectly()
        {
            // Arrange
            AdoptionApplication application = new AdoptionApplication();
            string newStatus = "Approved";

            // Act
            application.UpdateApplicationStatus(newStatus);

            // Assert
            Assert.AreEqual("Approved", application.ApplicationStatus);
        }

        [TestMethod]
        public void GetApplicationDetails_ReturnsCorrectApplicationDetails()
        {
            // Arrange
            AdoptionApplication application = new AdoptionApplication();

            application.ApplicationID = 101;
            application.Pet = new Pet { PetName = "Bob" };
            application.Applicant = new Applicant { ApplicantName = "John" };
            application.ApplicationDate = new DateTime(2026, 12, 4);
            application.ReasonForAdoption = "I want to provide a loving home.";
            application.ApplicationStatus = "Pending";

            // Act
            string result = application.GetApplicationDetails();

            // Assert
            Assert.IsTrue(result.Contains("Application ID: 101"));
            Assert.IsTrue(result.Contains("Pet: Bob"));
            Assert.IsTrue(result.Contains("Applicant: John"));
            Assert.IsTrue(result.Contains("Reason for Adoption: I want to provide a loving home."));
            Assert.IsTrue(result.Contains("Application Status: Pending"));
        }


        [TestMethod]
        public void UpdateApplicationStatus_ThrowsException_WhenStatusIsInvalid()
        {
            // Arrange
            AdoptionApplication application = new AdoptionApplication();

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() =>
                application.UpdateApplicationStatus("InvalidStatus"));
        }
    }
}