using System;

namespace PetAdoptionSystem
{
    public class Authentication
    {
        private string AdminUsername = "user123"; // private to prevent direct access to them from outside the class.
        private string AdminPasswordHash = "12345";

        public bool ValidateCredentials(string username, string password)
        {
            // Checks whether both the username and password are correct.
            if (username == AdminUsername && password == AdminPasswordHash)
            {
                return true; // Returns true if both credentials match.
            }
            else
            {
                return false; // Returns false if either credential is incorrect.
            }
        }
    }
}
