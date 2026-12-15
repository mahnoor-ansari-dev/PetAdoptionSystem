// Imports MSTest, which provides tools for writing and running unit tests.
using Microsoft.VisualStudio.TestTools.UnitTesting;
// Imports the main project so we can access the Pet class.
using PetAdoptionSystem;

// Defines the namespace for the test project.
namespace PetAdoptionSystem.Tests
{
    [TestClass] // Marks this class as a test class.
    public class PetTests
    {
        [TestMethod] // Tests whether the pet information is updated correctly.
        public void UpdatePetDetails_UpdatesPetInformationCorrectly()
        {
            // ARRANGE: Create a new Pet object.
            Pet pet = new Pet();

            // ACT: Call UpdatePetDetails and provide the new pet information.
            pet.UpdatePetDetails(
                "Bob",
                "Dog",
                "Golden Retriever",
                3,
                "Male",
                "Friendly"
            );

            // ASSERT: Check whether each property contains the expected value.
            Assert.AreEqual("Bob", pet.PetName);
            Assert.AreEqual("Dog", pet.Species);
            Assert.AreEqual("Golden Retriever", pet.Breed);
            Assert.AreEqual(3, pet.Age);
            Assert.AreEqual("Male", pet.Gender);
            Assert.AreEqual("Friendly", pet.Personality);
        }

        [TestMethod] // Tests whether GetPetDetails returns the correct pet information.
        public void GetPetDetails_ReturnsCorrectPetDetails()
        {
            // ARRANGE: Create a Pet object and assign sample values to its properties.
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

            // ACT: Call GetPetDetails and store the returned string.
            string result = pet.GetPetDetails();

            // ASSERT: Check whether the returned string contains the expected information.
            Assert.IsTrue(result.Contains("Pet ID: 1"));
            Assert.IsTrue(result.Contains("Name: Bob"));
            Assert.IsTrue(result.Contains("Species: Dog"));
            Assert.IsTrue(result.Contains("Status: Available"));
        }

        [TestMethod] // Tests whether UpdatePetDetails rejects a negative pet age.
        public void UpdatePetDetails_ThrowsException_WhenAgeIsNegative()
        {
            // ARRANGE: Create a new Pet object.
            Pet pet = new Pet();

            // ACT & ASSERT: Check that passing a negative age throws an ArgumentException.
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