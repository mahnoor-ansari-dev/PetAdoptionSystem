// Imports MSTest, which provides the tools needed to write and run unit tests.
using Microsoft.VisualStudio.TestTools.UnitTesting;

// Imports the main project so we can access the Applicant class.
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{ 

    [TestClass] // Marks this class as a test class.
    public class ApplicantTests
    {
        [TestMethod] // Tests whether valid applicant details pass validation.
        public void ValidateApplicantDetails_ReturnsTrue_WhenDetailsAreValid()
        {
            // ARRANGE: Create an Applicant object and provide valid test details.
            Applicant applicant = new Applicant //Creates an Applicant object and assigns values to its properties immediately.
            {
                ApplicantName = "John",
                ContactNumber = "0501234567",
                Email = "john@gmail.com",
                Address = "Fujairah"
            };
            // ACT: Call the validation method and store its result.
            bool result = applicant.ValidateApplicantDetails();
            
            // ASSERT: Check that the validation result is true.
            Assert.IsTrue(result);
        }

        [TestMethod] // Tests whether validation fails when the email format is invalid.
        public void ValidateApplicantDetails_ReturnsFalse_WhenEmailIsInvalid()
        {
            // ARRANGE: Create an Applicant object with an invalid email address.
            Applicant applicant = new Applicant
            {
                ApplicantName = "John",
                ContactNumber = "0501234567",
                Email = "johngmail.com",
                Address = "Fujairah"
            };

            // ACT: Call the validation method.
            bool result = applicant.ValidateApplicantDetails();

            // ASSERT: Check that the validation result is false.
            Assert.IsFalse(result);
        }



        [TestMethod] // Tests whether validation fails when the email address is incomplete.
        public void ValidateApplicantDetails_ReturnsFalse_WhenEmailIsIncomplete()
        {
            // ARRANGE: Create an Applicant object with an incomplete email address.
            Applicant applicant = new Applicant
            {
                ApplicantName = "John",
                ContactNumber = "0501234567",
                Email = "john@",
                Address = "Fujairah"
            };

            // ACT: Call the validation method.
            bool result = applicant.ValidateApplicantDetails();

            // ASSERT: Check that the validation result is false.
            Assert.IsFalse(result);
        }


    }
}