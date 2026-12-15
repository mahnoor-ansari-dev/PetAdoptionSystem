// Imports the MSTest framework, which provides tools for writing and running unit tests.
using Microsoft.VisualStudio.TestTools.UnitTesting;

// Imports the main project so we can access classes such as AdoptionApplication, Pet and Applicant.
using PetAdoptionSystem;


namespace PetAdoptionSystem.Tests
{
    [TestClass]   // Identifies this class as a test class so MSTest can discover its test methods.
    public class AdoptionApplicationTests
    {
        [TestMethod] // Identifies this method as an individual unit test.
        public void UpdateApplicationStatus_UpdatesStatusCorrectly()
        {
            
            // ARRANGE: Create the object and prepare the data needed for the test.
            AdoptionApplication application = new AdoptionApplication();
            string newStatus = "Approved";

            // ACT: Call the method we want to test.
            application.UpdateApplicationStatus(newStatus);

            // ASSERT: Check whether the actual status matches the expected status.
            Assert.AreEqual("Approved", application.ApplicationStatus);
        }
         
        [TestMethod] // Tests whether GetApplicationDetails returns the correct application information.
        public void GetApplicationDetails_ReturnsCorrectApplicationDetails()
        {
            // ARRANGE: Create an AdoptionApplication object.
            AdoptionApplication application = new AdoptionApplication();


            application.ApplicationID = 101; // Give the application its test data.
            application.Pet = new Pet { PetName = "Bob" }; // Create a Pet object and assign its name.
            application.Applicant = new Applicant { ApplicantName = "John" }; // Create an Applicant object and assign their name.
            application.ApplicationDate = new DateTime(2026, 12, 4); // Set the application date.
            application.ReasonForAdoption = "I want to provide a loving home."; // Set the reason for adoption.
            application.ApplicationStatus = "Pending"; // Set the application status.

            // ACT: Call GetApplicationDetails and store the returned string.
            string result = application.GetApplicationDetails();

            // ASSERT: Check whether the returned string contains the expected information.
            Assert.IsTrue(result.Contains("Application ID: 101"));
            Assert.IsTrue(result.Contains("Pet: Bob"));
            Assert.IsTrue(result.Contains("Applicant: John"));
            Assert.IsTrue(result.Contains("Reason for Adoption: I want to provide a loving home."));
            Assert.IsTrue(result.Contains("Application Status: Pending"));
        }


        [TestMethod] // Tests whether an invalid application status causes an exception.
        public void UpdateApplicationStatus_ThrowsException_WhenStatusIsInvalid()
        {
            // ARRANGE: Create an AdoptionApplication object.
            AdoptionApplication application = new AdoptionApplication();

            // ACT & ASSERT: Check that passing an invalid status throws an ArgumentException.
            Assert.ThrowsExactly<ArgumentException>(() =>
                application.UpdateApplicationStatus("InvalidStatus"));
        }
    }
}