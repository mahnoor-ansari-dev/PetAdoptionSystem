//It stores and manages applicant information.

using System;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace PetAdoptionSystem
{
    // Represents an applicant who wants to adopt a pet.
    public class Applicant
    {
        // Properties used to store the applicant's personal information.
        public string ApplicantName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        // Updates the applicant's details with the provided information.
        public void UpdateApplicantDetails(string name, string contactNumber, string email, string address)
        {
            // Assigns the new values to the applicant's properties.
            ApplicantName = name;
            ContactNumber = contactNumber;
            Email = email;
            Address = address;
        }

        // Returns the applicant's details as a formatted string.
        public string GetApplicantDetails()
        {
            return "\nApplicant Name: " + ApplicantName +
                   "\nContact Number: " + ContactNumber +
                   "\nEmail: " + Email +
                   "\nAddress: " + Address;
        }

        // Checks whether all applicant details are provided and the email format is valid.
        public bool ValidateApplicantDetails()
        {
            return !string.IsNullOrWhiteSpace(ApplicantName) && //logical AND
                   !string.IsNullOrWhiteSpace(ContactNumber) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Address) &&
                   System.Text.RegularExpressions.Regex.IsMatch( //Regular Expression. It checks whether text matches a particular pattern.
                       Email,
                       @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
