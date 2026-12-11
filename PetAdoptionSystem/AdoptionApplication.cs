using System;

namespace PetAdoptionSystem
{
    public class AdoptionApplication
    {
        public int ApplicationID { get; set; }
        public Pet Pet { get; set; }
        public Applicant Applicant { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string ReasonForAdoption { get; set; }
        public string ApplicationStatus { get; set; }

        public void UpdateApplicationStatus(string status)
        {
            if (status != "Pending" && status != "Approved" && status != "Rejected")
            {
                throw new ArgumentException("Invalid application status.");
            }

            ApplicationStatus = status;
        }

        public void UpdateReasonForAdoption(string reason)
        {
            ReasonForAdoption = reason;
        }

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