using Microsoft.VisualStudio.TestTools.UnitTesting;
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{
    [TestClass]
    public class ApplicantTests
    {
        [TestMethod]
        public void ValidateApplicantDetails_ReturnsTrue_WhenDetailsAreValid()
        {
            // Arrange
            Applicant applicant = new Applicant
            {
                ApplicantName = "John",
                ContactNumber = "0501234567",
                Email = "john@gmail.com",
                Address = "Fujairah"
            };
            // Act
            bool result = applicant.ValidateApplicantDetails();
            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateApplicantDetails_ReturnsFalse_WhenEmailIsInvalid()
        {
            // Arrange
            Applicant applicant = new Applicant
            {
                ApplicantName = "John",
                ContactNumber = "0501234567",
                Email = "johngmail.com",
                Address = "Fujairah"
            };

            // Act
            bool result = applicant.ValidateApplicantDetails();

            // Assert
            Assert.IsFalse(result);
        }



        [TestMethod]
        public void ValidateApplicantDetails_ReturnsFalse_WhenEmailIsIncomplete()
        {
            // Arrange
            Applicant applicant = new Applicant
            {
                ApplicantName = "John",
                ContactNumber = "0501234567",
                Email = "john@",
                Address = "Fujairah"
            };

            // Act
            bool result = applicant.ValidateApplicantDetails();

            // Assert
            Assert.IsFalse(result);
        }


    }
}