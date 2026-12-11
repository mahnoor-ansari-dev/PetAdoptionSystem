using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;

namespace PetAdoptionSystem
{
    public class ApplicationManager
    {

        public bool SubmitApplication(AdoptionApplication application)
        {
            if (application == null || application.Pet == null || application.Applicant == null)
            {
                return false;
            }

            application.ApplicationStatus = "Pending";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
            INSERT INTO dbo.AdoptionApplications
            (PetID, ApplicantFullName, Email, Phone, ApplicantAddress,
             ReasonToAdopt, ApplicationStatus)
            OUTPUT INSERTED.ApplicationID
            VALUES
            (@PetID, @ApplicantFullName, @Email, @Phone, @ApplicantAddress,
             @ReasonToAdopt, @ApplicationStatus)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PetID", application.Pet.PetID);
                    command.Parameters.AddWithValue("@ApplicantFullName", application.Applicant.ApplicantName);
                    command.Parameters.AddWithValue("@Email", application.Applicant.Email);
                    command.Parameters.AddWithValue("@Phone", application.Applicant.ContactNumber);
                    command.Parameters.AddWithValue("@ApplicantAddress", application.Applicant.Address);
                    command.Parameters.AddWithValue("@ReasonToAdopt", application.ReasonForAdoption);
                    command.Parameters.AddWithValue("@ApplicationStatus", application.ApplicationStatus);

                    int generatedID = Convert.ToInt32(command.ExecuteScalar());

                    application.ApplicationID = generatedID;
                }
            }

            return true;
        }

        public List<AdoptionApplication> GetAllApplications()
        {
            List<AdoptionApplication> applications = new List<AdoptionApplication>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                A.ApplicationID,
                A.PetID,
                A.ApplicantFullName,
                A.Email,
                A.Phone,
                A.ApplicantAddress,
                A.ReasonToAdopt,
                A.ApplicationStatus,
                A.ApplicationDate,
                P.PetName,
                P.Species,
                P.Breed,
                P.Age,
                P.Gender,
                P.Personality,
                P.AdoptionStatus,
                P.PetImage
            FROM dbo.AdoptionApplications A
            INNER JOIN dbo.Pets P
                ON A.PetID = P.PetID
            ORDER BY A.ApplicationDate ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Create the Pet object
                        Pet pet = new Pet();

                        pet.PetID = Convert.ToInt32(reader["PetID"]);
                        pet.PetName = reader["PetName"].ToString();
                        pet.Species = reader["Species"].ToString();
                        pet.Breed = reader["Breed"].ToString();
                        pet.Age = Convert.ToInt32(reader["Age"]);
                        pet.Gender = reader["Gender"].ToString();
                        pet.Personality = reader["Personality"].ToString();
                        pet.AdoptionStatus = reader["AdoptionStatus"].ToString();

                        byte[] imageBytes = (byte[])reader["PetImage"];

                        using (MemoryStream imageStream = new MemoryStream(imageBytes))
                        {
                            pet.PetImage = new Bitmap(imageStream);
                        }

                        // Create the Applicant object
                        Applicant applicant = new Applicant();

                        applicant.UpdateApplicantDetails(
                            reader["ApplicantFullName"].ToString(),
                            reader["Phone"].ToString(),
                            reader["Email"].ToString(),
                            reader["ApplicantAddress"].ToString()
                        );

                        // Create the AdoptionApplication object
                        AdoptionApplication application = new AdoptionApplication();

                        application.ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                        application.Pet = pet;
                        application.Applicant = applicant;
                        application.ReasonForAdoption = reader["ReasonToAdopt"].ToString();
                        application.ApplicationStatus = reader["ApplicationStatus"].ToString();
                        application.ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);

                        applications.Add(application);
                    }
                }
            }

            return applications;
        }

        public List<AdoptionApplication> GetPendingApplications()
        {
            return GetAllApplications()
                .Where(a => string.Equals(
                    a.ApplicationStatus,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }



        public List<AdoptionApplication> GetRecentApplications(int count)
        {
            List<AdoptionApplication> applications = new List<AdoptionApplication>();

            if (count <= 0)
            {
                return applications;
            }

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT TOP (@Count)
                        A.ApplicationID,
                        A.PetID,
                        A.ApplicantFullName,
                        A.Email,
                        A.Phone,
                        A.ApplicantAddress,
                        A.ReasonToAdopt,
                        A.ApplicationStatus,
                        A.ApplicationDate,
                        P.PetName,
                        P.Species,
                        P.Breed,
                        P.Age,
                        P.Gender,
                        P.Personality,
                        P.AdoptionStatus,
                        P.PetImage
                    FROM dbo.AdoptionApplications A
                    INNER JOIN dbo.Pets P
                        ON A.PetID = P.PetID
                    ORDER BY A.ApplicationDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Count", count);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Create the Pet object
                            Pet pet = new Pet();

                            pet.PetID = Convert.ToInt32(reader["PetID"]);
                            pet.PetName = reader["PetName"].ToString();
                            pet.Species = reader["Species"].ToString();
                            pet.Breed = reader["Breed"].ToString();
                            pet.Age = Convert.ToInt32(reader["Age"]);
                            pet.Gender = reader["Gender"].ToString();
                            pet.Personality = reader["Personality"].ToString();
                            pet.AdoptionStatus = reader["AdoptionStatus"].ToString();

                            byte[] imageBytes = (byte[])reader["PetImage"];

                            using (MemoryStream imageStream = new MemoryStream(imageBytes))
                            {
                                pet.PetImage = new Bitmap(imageStream);
                            }

                            // Create the Applicant object
                            Applicant applicant = new Applicant();

                            applicant.UpdateApplicantDetails(
                                reader["ApplicantFullName"].ToString(),
                                reader["Phone"].ToString(),
                                reader["Email"].ToString(),
                                reader["ApplicantAddress"].ToString()
                            );

                            // Create the AdoptionApplication object
                            AdoptionApplication application = new AdoptionApplication();

                            application.ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                            application.Pet = pet;
                            application.Applicant = applicant;
                            application.ReasonForAdoption = reader["ReasonToAdopt"].ToString();
                            application.ApplicationStatus = reader["ApplicationStatus"].ToString();
                            application.ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);

                            applications.Add(application);
                        }
                    }
                }
            }

            return applications;
        }



        public bool ApproveApplication(int applicationID)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Update application status and retrieve its Pet ID
                        string applicationQuery = @"
                    UPDATE A
                    SET A.ApplicationStatus = 'Approved'
                    OUTPUT INSERTED.PetID
                    FROM dbo.AdoptionApplications A
                    INNER JOIN dbo.Pets P
                        ON A.PetID = P.PetID
                    WHERE A.ApplicationID = @ApplicationID
                    AND A.ApplicationStatus = 'Pending'
                    AND P.AdoptionStatus = 'Available'";

                        int petID;

                        using (SqlCommand command = new SqlCommand(applicationQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ApplicationID", applicationID);

                            object result = command.ExecuteScalar();
                            
                            if (result == null)
                            {
                                transaction.Rollback();
                                return false;
                            }

                            petID = Convert.ToInt32(result);
                        }

                        // Update the pet's adoption status
                        string petQuery = @"
                    UPDATE dbo.Pets
                    SET AdoptionStatus = 'Adopted'
                    WHERE PetID = @PetID";

                        using (SqlCommand command = new SqlCommand(petQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@PetID", petID);

                            command.ExecuteNonQuery();
                        }

                        // Reject all other pending applications for the same pet
                        string rejectOtherApplicationsQuery = @"
                            UPDATE dbo.AdoptionApplications
                            SET ApplicationStatus = 'Rejected'
                            WHERE PetID = @PetID
                            AND ApplicationID <> @ApplicationID
                            AND ApplicationStatus = 'Pending'";

                        using (SqlCommand command = new SqlCommand(rejectOtherApplicationsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@PetID", petID);
                            command.Parameters.AddWithValue("@ApplicationID", applicationID);

                            command.ExecuteNonQuery();
                        }

                        // Save all changes together
                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool RejectApplication(int applicationID)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.AdoptionApplications
            SET ApplicationStatus = 'Rejected'
            WHERE ApplicationID = @ApplicationID
            AND ApplicationStatus = 'Pending'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", applicationID);

                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }

        }


        public AdoptionApplication? CheckApplicationStatus(int applicationID, string email)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        A.ApplicationID,
                        A.ApplicationStatus,
                        A.ApplicationDate,
                        A.ApplicantFullName,
                        P.PetName
                    FROM dbo.AdoptionApplications A
                    INNER JOIN dbo.Pets P
                        ON A.PetID = P.PetID
                    WHERE A.ApplicationID = @ApplicationID
                    AND A.Email = @Email";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", applicationID);
                    command.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Applicant applicant = new Applicant();

                            applicant.UpdateApplicantDetails(
                                reader["ApplicantFullName"].ToString(),
                                "",
                                email,
                                ""
                            );

                            Pet pet = new Pet();
                            pet.PetName = reader["PetName"].ToString();

                            AdoptionApplication application = new AdoptionApplication();

                            application.ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                            application.ApplicationStatus = reader["ApplicationStatus"].ToString();
                            application.ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                            application.Applicant = applicant;
                            application.Pet = pet;

                            return application;
                        }
                    }
                }
            }

            return null;
        }




        public int GetPendingApplicationsCount()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT COUNT(*)
                         FROM AdoptionApplications
                         WHERE ApplicationStatus = 'Pending'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }


    }
}
