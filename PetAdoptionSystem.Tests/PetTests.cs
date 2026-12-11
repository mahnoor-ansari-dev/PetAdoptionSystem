using Microsoft.VisualStudio.TestTools.UnitTesting;
using PetAdoptionSystem;

namespace PetAdoptionSystem.Tests
{
    [TestClass]
    public class PetTests
    {
        [TestMethod]
        public void UpdatePetDetails_UpdatesPetInformationCorrectly()
        {
            // Arrange
            Pet pet = new Pet();

            // Act
            pet.UpdatePetDetails(
                "Bob",
                "Dog",
                "Golden Retriever",
                3,
                "Male",
                "Friendly"
            );

            // Assert
            Assert.AreEqual("Bob", pet.PetName);
            Assert.AreEqual("Dog", pet.Species);
            Assert.AreEqual("Golden Retriever", pet.Breed);
            Assert.AreEqual(3, pet.Age);
            Assert.AreEqual("Male", pet.Gender);
            Assert.AreEqual("Friendly", pet.Personality);
        }

        [TestMethod]
        public void GetPetDetails_ReturnsCorrectPetDetails()
        {
            // Arrange
            Pet pet = new Pet
            {
                PetID = 1,
                PetName = "Bob",
                Species = "Dog",
                Breed = "Golden Retriever",
                Age = 3,
                Gender = "Male",
                Personality = "Friendly",
                AdoptionStatus = "Available"
            };

            // Act
            string result = pet.GetPetDetails();

            // Assert
            Assert.IsTrue(result.Contains("Pet ID: 1"));
            Assert.IsTrue(result.Contains("Name: Bob"));
            Assert.IsTrue(result.Contains("Species: Dog"));
            Assert.IsTrue(result.Contains("Status: Available"));
        }

        [TestMethod]
        public void UpdatePetDetails_ThrowsException_WhenAgeIsNegative()
        {
            // Arrange
            Pet pet = new Pet();

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() =>
                pet.UpdatePetDetails(
                    "Bob",
                    "Dog",
                    "Golden Retriever",
                    -3,
                    "Male",
                    "Friendly"
                ));
        }

    }
}