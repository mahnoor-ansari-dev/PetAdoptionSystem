using System;

namespace PetAdoptionSystem
{
    public class Applicant
    {
        public string ApplicantName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public void UpdateApplicantDetails(string name, string contactNumber, string email, string address)
        {
            ApplicantName = name;
            ContactNumber = contactNumber;
            Email = email;
            Address = address;
        }

        public string GetApplicantDetails()
        {
            return "\nApplicant Name: " + ApplicantName +
                   "\nContact Number: " + ContactNumber +
                   "\nEmail: " + Email +
                   "\nAddress: " + Address;
        }

        public bool ValidateApplicantDetails()
        {
            return !string.IsNullOrWhiteSpace(ApplicantName) &&
                   !string.IsNullOrWhiteSpace(ContactNumber) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Address) &&
                   System.Text.RegularExpressions.Regex.IsMatch(
                       Email,
                       @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
