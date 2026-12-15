using System;

namespace PetAdoptionSystem
{

    // Represents an adoption application submitted by an applicant for a pet.
    public class AdoptionApplication
    {

        // Properties used to store information about the adoption application.
        public int ApplicationID { get; set; }

        public Pet Pet { get; set; } //contains references to objects of two other classes
        public Applicant Applicant { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string ReasonForAdoption { get; set; }
        public string ApplicationStatus { get; set; }

        // Updates the application status after checking whether it is valid.
        public void UpdateApplicationStatus(string status)
        {
            // Ensures that only the allowed application statuses are used.
            if (status != "Pending" && status != "Approved" && status != "Rejected")
            {
                // Throws an exception if an invalid status is provided.
                throw new ArgumentException("Invalid application status.");
            }

            // Assigns the validated status to the application.
            ApplicationStatus = status;
        }

        //// Updates the applicant's reason for wanting to adopt the pet.
        public void UpdateReasonForAdoption(string reason)
        {
            ReasonForAdoption = reason;
        }

        // Returns the adoption application's details as a formatted string.
        public string GetApplicationDetails()
        {
            return "Application ID: " + ApplicationID +
                   "\nPet: " + (Pet != null ? Pet.PetName : "Not assigned") +
                   "\nApplicant: " + (Applicant != null ? Applicant.ApplicantName : "Not assigned") +
                   "\nApplication Date: " + ApplicationDate +
                   "\nReason for Adoption: " + ReasonForAdoption +
                   "\nApplication Status: " + ApplicationStatus;
        }
    }
}