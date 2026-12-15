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
        // Submits a new adoption application to the database.
        public bool SubmitApplication(AdoptionApplication application)
        {
            // Checks whether the application, pet and applicant objects exist.
            if (application == null || application.Pet == null || application.Applicant == null)
            {
                return false;
            }

            // Sets the initial status of a submitted application to Pending.
            application.ApplicationStatus = "Pending";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                
                // SQL query to insert the application and return its generated ID.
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
                    // Supplies the pet and applicant information to the SQL query.
                    command.Parameters.AddWithValue("@PetID", application.Pet.PetID);
                    command.Parameters.AddWithValue("@ApplicantFullName", application.Applicant.ApplicantName);
                    command.Parameters.AddWithValue("@Email", application.Applicant.Email);
                    command.Parameters.AddWithValue("@Phone", application.Applicant.ContactNumber);
                    command.Parameters.AddWithValue("@ApplicantAddress", application.Applicant.Address);
                    command.Parameters.AddWithValue("@ReasonToAdopt", application.ReasonForAdoption);
                    command.Parameters.AddWithValue("@ApplicationStatus", application.ApplicationStatus);

                    // Executes the INSERT query and retrieves the generated application ID.
                    int generatedID = Convert.ToInt32(command.ExecuteScalar());

                    // Stores the generated ID in the application object.
                    application.ApplicationID = generatedID;
                }
            }

            return true;
        }

        // Retrieves all adoption applications along with their associated pet information.
        public List<AdoptionApplication> GetAllApplications()
        {
            // Creates a list to store the retrieved applications.
            List<AdoptionApplication> applications = new List<AdoptionApplication>();

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Retrieves application and pet details by joining both database tables.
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
                {
                    // Executes the query and reads the returned database records.
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Converts the current database record into an application object.
                            applications.Add(MapApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }


        // Converts a database record into an AdoptionApplication object.
        private AdoptionApplication MapApplication(SqlDataReader reader)
        {
            // Creates a Pet object using the retrieved pet information.
            Pet pet = new Pet();

            pet.PetID = Convert.ToInt32(reader["PetID"]);
            pet.PetName = reader["PetName"].ToString();
            pet.Species = reader["Species"].ToString();
            pet.Breed = reader["Breed"].ToString();
            pet.Age = Convert.ToInt32(reader["Age"]);
            pet.Gender = reader["Gender"].ToString();
            pet.Personality = reader["Personality"].ToString();
            pet.AdoptionStatus = reader["AdoptionStatus"].ToString();

            // Retrieves the pet image stored as binary data.
            byte[] imageBytes = (byte[])reader["PetImage"];

            // Converts the binary image data back into an Image object.
            using (MemoryStream imageStream = new MemoryStream(imageBytes))
            {
                pet.PetImage = new Bitmap(imageStream);
            }

            // Create the Applicant object using the retrieved applicant information
            Applicant applicant = new Applicant();

            applicant.UpdateApplicantDetails(
                reader["ApplicantFullName"].ToString(),
                reader["Phone"].ToString(),
                reader["Email"].ToString(),
                reader["ApplicantAddress"].ToString()
            );

            // Create the AdoptionApplication object
            AdoptionApplication application = new AdoptionApplication();

            // Assigns the retrieved information to the application object.
            application.ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
            application.Pet = pet;
            application.Applicant = applicant;
            application.ReasonForAdoption = reader["ReasonToAdopt"].ToString();
            application.ApplicationStatus = reader["ApplicationStatus"].ToString();
            application.ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);

            return application; // Returns the fully populated application object.
        }


        // Retrieves only applications whose status is Pending.
        public List<AdoptionApplication> GetPendingApplications()
        {
            return GetAllApplications()
                .Where(a => string.Equals(
                    a.ApplicationStatus,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }


        // Retrieves a specified number of the most recent adoption applications.
        public List<AdoptionApplication> GetRecentApplications(int count)
        {
            // Creates a list to store the retrieved applications.
            List<AdoptionApplication> applications = new List<AdoptionApplication>();

            // Returns an empty list if the requested count is invalid.
            if (count <= 0)
            {
                return applications;
            }

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Retrieves the requested number of newest applications.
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
                    // Specifies how many recent applications should be retrieved.
                    command.Parameters.AddWithValue("@Count", count);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Converts each database record into an application object.
                            applications.Add(MapApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }


        // Approves a pending application if the pet is still available.
        public bool ApproveApplication(int applicationID)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Starts a transaction so related database changes can be handled together.
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Approves the selected pending application and retrieves its PetID.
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

                            // Executes the update and retrieves the associated PetID.
                            object result = command.ExecuteScalar();

                            // Stops the transaction if the application cannot be approved.
                            if (result == null)
                            {
                                transaction.Rollback();
                                return false;
                            }

                            petID = Convert.ToInt32(result);
                        }

                        // Updates the pet's adoption status to Adopted.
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

                        // Permanently saves all the changes made during the transaction.
                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        // Reverses the transaction if an error occurs.
                        transaction.Rollback();
                        throw; // Passes the exception to the calling code.
                    }
                }
            }
        }

        // Rejects an application only if it is currently Pending.
        public bool RejectApplication(int applicationID)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Updates the selected pending application to Rejected.
                string query = @"
                    UPDATE dbo.AdoptionApplications
                    SET ApplicationStatus = 'Rejected'
                    WHERE ApplicationID = @ApplicationID
                    AND ApplicationStatus = 'Pending'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Supplies the application ID to the query.
                    command.Parameters.AddWithValue("@ApplicationID", applicationID);

                    // Executes the update and checks how many rows were affected.
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }

        }

        // Retrieves an application using its ID and the applicant's email address.
        public AdoptionApplication? CheckApplicationStatus(int applicationID, string email)
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Retrieves application and pet details matching the supplied ID and email.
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
                        // Checks whether a matching application was found.
                        if (reader.Read())
                        {
                            // Creates an Applicant object using the retrieved information.
                            Applicant applicant = new Applicant();

                            applicant.UpdateApplicantDetails(
                                reader["ApplicantFullName"].ToString(),
                                "",
                                email,
                                ""
                            );

                            // Creates a Pet object containing the pet's name.
                            Pet pet = new Pet();
                            pet.PetName = reader["PetName"].ToString();

                            // Creates the application object with the retrieved status details.
                            AdoptionApplication application = new AdoptionApplication();

                            application.ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                            application.ApplicationStatus = reader["ApplicationStatus"].ToString();
                            application.ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                            application.Applicant = applicant;
                            application.Pet = pet;

                            return application; // Returns null if no matching application is found.
                        }
                    }
                }
            }

            return null;
        }



        // Retrieves the total number of pending adoption applications.
        public int GetPendingApplicationsCount()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                // Counts applications whose status is Pending.
                string query = @"SELECT COUNT(*)
                         FROM AdoptionApplications
                         WHERE ApplicationStatus = 'Pending'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    // Executes the query and returns the pending application count.
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }


    }
}
