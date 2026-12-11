using System;
using System.Drawing;

namespace PetAdoptionSystem
{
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

        public void UpdatePetDetails(string petName, string species, string breed, int age, string gender, string personality)
        {
            if (age < 0)
            {
                throw new ArgumentException("Pet age cannot be negative.");
            }

            PetName = petName;
            Species = species;
            Breed = breed;
            Age = age;
            Gender = gender;
            Personality = personality;
        }

        public void UpdateAdoptionStatus(string status)
        {
            AdoptionStatus = status;
        }

        public string GetPetDetails()
        {
            return $"Pet ID: {PetID}, Name: {PetName}, Species: {Species}, Breed: {Breed}, Age: {Age}, Gender: {Gender}, Personality: {Personality}, Status: {AdoptionStatus}";
        }
    }
}
