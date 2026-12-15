using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Drawing;

namespace PetAdoptionSystem
{
    public class PetManager
    {

        // Adds a new pet record to the database.
        public bool AddPet(Pet pet)
        {
            // Checks whether a valid Pet object was provided.
            if (pet == null)
            {
                return false;
            }

            try
            {
                byte[] imageData; //stores binary data.

                // Converts the pet image into a byte array for database storage in a binary column.
                using (MemoryStream ms = new MemoryStream())
                {
                    pet.PetImage.Save(ms, ImageFormat.Png);
                    imageData = ms.ToArray();
                }

                // Creates a database connection.
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    // SQL query to insert a new pet and return its generated ID.
                    string query = @"INSERT INTO Pets
                            (PetName, Species, Breed, Age, Gender,
                            AdoptionStatus, Personality, PetImage)
                            OUTPUT INSERTED.PetID
                            VALUES
                            (@PetName, @Species, @Breed, @Age, @Gender,
                            @AdoptionStatus, @Personality, @PetImage)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Supplies the values for the SQL query parameters.
                        command.Parameters.AddWithValue("@PetName", pet.PetName);
                        command.Parameters.AddWithValue("@Species", pet.Species);
                        command.Parameters.AddWithValue("@Breed", pet.Breed);
                        command.Parameters.AddWithValue("@Age", pet.Age);
                        command.Parameters.AddWithValue("@Gender", pet.Gender);
                        command.Parameters.AddWithValue("@AdoptionStatus", pet.AdoptionStatus);
                        command.Parameters.AddWithValue("@Personality", pet.Personality);
                        command.Parameters.Add("@PetImage", System.Data.SqlDbType.VarBinary).Value = imageData; // Adds the pet image as binary data.

                        connection.Open(); // Opens the database connection.

                        pet.PetID = Convert.ToInt32(command.ExecuteScalar()); // Executes the INSERT query and retrieves the generated PetID.

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show( // Displays an error if the pet could not be saved.
                    "Error saving pet to database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public bool UpdatePet(Pet pet)
        {
            // Checks whether the Pet object and its image are available.
            if (pet == null || pet.PetImage == null)
            {
                return false;
            }

            try
            {
                byte[] imageData;

                // Converts the pet image into PNG binary data.
                using (MemoryStream ms = new MemoryStream())
                {
                    pet.PetImage.Save(ms, ImageFormat.Png);
                    imageData = ms.ToArray();
                }

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    // Updates the pet's details using its PetID.
                    string query = @"UPDATE Pets
                             SET PetName = @PetName,
                                 Species = @Species,
                                 Breed = @Breed,
                                 Age = @Age,
                                 Gender = @Gender,
                                 AdoptionStatus = @AdoptionStatus,
                                 Personality = @Personality,
                                 PetImage = @PetImage
                             WHERE PetID = @PetID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // supplies the pet ID and updated values to the query.
                        command.Parameters.AddWithValue("@PetID", pet.PetID);
                        command.Parameters.AddWithValue("@PetName", pet.PetName);
                        command.Parameters.AddWithValue("@Species", pet.Species);
                        command.Parameters.AddWithValue("@Breed", pet.Breed);
                        command.Parameters.AddWithValue("@Age", pet.Age);
                        command.Parameters.AddWithValue("@Gender", pet.Gender);
                        command.Parameters.AddWithValue("@AdoptionStatus", pet.AdoptionStatus);
                        command.Parameters.AddWithValue("@Personality", pet.Personality);
                        command.Parameters.Add("@PetImage", System.Data.SqlDbType.VarBinary).Value = imageData;

                        connection.Open();

                        // Executes the UPDATE query and returns the number of affected rows.
                        int rowsAffected = command.ExecuteNonQuery();

                        // Returns true if at least one record was updated.
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show( // Displays an error if the pet could not be updated.
                    "Error updating pet in database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public bool DeletePet(int petID) // Deletes a pet record from the database using its PetID.
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {

                    string query = "DELETE FROM Pets WHERE PetID = @PetID"; // SQL query to delete the pet with the specified ID.

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PetID", petID); // Supplies the ID of the pet to delete.

                        connection.Open();

                        // Executes the DELETE query and checks the number of affected rows.
                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show( // Displays an error if the pet could not be deleted.
                    "Error deleting pet from database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public List<Pet> GetAllPets() // Retrieves all pet records from the database.
        {
            List<Pet> pets = new List<Pet>(); // Creates a list to store the retrieved pet objects.

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    // SQL query to retrieve all pet records.
                    string query = "SELECT * FROM Pets";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        // Executes the SELECT query and reads the returned records.
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read()) // Processes each record returned by the database.
                            {
                                Pet pet = new Pet(); // Creates a Pet object for the current database record.

                                // Copies the database values into the Pet object's properties.
                                pet.PetID = Convert.ToInt32(reader["PetID"]);
                                pet.PetName = reader["PetName"].ToString() ?? string.Empty;
                                pet.Species = reader["Species"].ToString() ?? string.Empty;
                                pet.Breed = reader["Breed"].ToString() ?? string.Empty;
                                pet.Age = Convert.ToInt32(reader["Age"]);
                                pet.Gender = reader["Gender"].ToString() ?? string.Empty;
                                pet.AdoptionStatus = reader["AdoptionStatus"].ToString() ?? string.Empty;
                                pet.Personality = reader["Personality"].ToString() ?? string.Empty;

                                // Retrieves the stored pet image as binary data.
                                byte[] imageData = (byte[])reader["PetImage"];

                                // Converts the binary image data back into an Image object.
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    pet.PetImage = new Bitmap(Image.FromStream(ms));
                                }

                                pets.Add(pet); // Adds the populated Pet object to the list.
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {  
                // Displays an error if the pet records could not be retrieved.
                MessageBox.Show(
                    "Error retrieving pets from database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return pets; // Returns the list of retrieved pets.
        }

        public List<Pet> GetAvailablePets() // Retrieves all pets and filters the list to include only available pets.
        {
            return GetAllPets()
                .Where(p => p.AdoptionStatus == "Available")
                .ToList();
        }


        // Gets the total number of pets directly from the database
        public int GetTotalPetsCount()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                // SQL query to count all pet records.
                string query = "SELECT COUNT(*) FROM dbo.Pets";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    // Executes the query and returns the total count.
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Gets the number of available pets directly from the database
        public int GetAvailablePetsCount()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                // SQL query to count pets with Available adoption status.
                string query = "SELECT COUNT(*) FROM dbo.Pets WHERE AdoptionStatus = @AdoptionStatus"; 

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AdoptionStatus", "Available");

                    connection.Open();

                    // Executes the query and returns the available pet count.
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }



        // Searches for pets using different details such as ID, name, species and breed.
        public List<Pet> SearchPets(string searchTerm)
        {
            // If no search term is entered, return all pets.
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllPets();
            }

            // Removes unnecessary spaces from the beginning and end.
            searchTerm = searchTerm.Trim();

            // Filters the pets based on whether any searchable field matches the search term.
            return GetAllPets().Where(p =>
               
                // Search by Pet ID
                $"PET{p.PetID:D3}".Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||

                // Search by Pet Name
                p.PetName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||

                // Search by Species
                p.Species.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||

                // Search by Breed
                p.Breed.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||

                // Search by Age
                p.Age.ToString().Contains(searchTerm) ||

                // Search by Gender
                p.Gender.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||

                // Search by Personality
                p.Personality.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)

            ).ToList();
        }
    }
}
