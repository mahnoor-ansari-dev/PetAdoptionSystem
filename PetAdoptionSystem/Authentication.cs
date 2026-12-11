using System;

namespace PetAdoptionSystem
{
    public class Authentication
    {
        private string AdminUsername = "user123";
        private string AdminPasswordHash = "12345";

        public bool ValidateCredentials(string username, string password)
        {
            if (username == AdminUsername && password == AdminPasswordHash)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
