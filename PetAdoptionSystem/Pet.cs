using System;
using System.Drawing;

namespace PetAdoptionSystem
{

    // Represents a pet in the adoption system.
    public class Pet
    {
        public int PetID { get; set; }
        public string PetName { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Personality { get; set; }
        public string AdoptionStatus { get; set; }
        public Image PetImage { get; set; }


        // Updates the pet's details with the new information provided.
        public void UpdatePetDetails(string petName, string species, string breed, int age, string gender, string personality)
        {
            // Checks that the pet's age is not negative.
            if (age < 0)
            {
                // Throws an exception if an invalid age is provided.
                throw new ArgumentException("Pet age cannot be negative.");
            }

            // Assigns the updated values to the pet's properties.
            PetName = petName;
            Species = species;
            Breed = breed;
            Age = age;
            Gender = gender;
            Personality = personality;
        }

        // Updates the adoption status of the pet.
        public void UpdateAdoptionStatus(string status)
        {
            AdoptionStatus = status;
        }

        // Returns the pet's details as a single formatted string.
        public string GetPetDetails()
        {
            return $"Pet ID: {PetID}, Name: {PetName}, Species: {Species}, Breed: {Breed}, Age: {Age}, Gender: {Gender}, Personality: {Personality}, Status: {AdoptionStatus}";
        }
    }
}
