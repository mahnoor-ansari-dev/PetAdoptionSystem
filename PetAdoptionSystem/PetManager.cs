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

        public bool AddPet(Pet pet)
        {
            if (pet == null)
            {
                return false;
            }

            try
            {
                byte[] imageData;

                using (MemoryStream ms = new MemoryStream())
                {
                    pet.PetImage.Save(ms, ImageFormat.Png);
                    imageData = ms.ToArray();
                }

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    string query = @"INSERT INTO Pets
                            (PetName, Species, Breed, Age, Gender,
                             AdoptionStatus, Personality, PetImage)
                            OUTPUT INSERTED.PetID
                            VALUES
                            (@PetName, @Species, @Breed, @Age, @Gender,
                             @AdoptionStatus, @Personality, @PetImage)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PetName", pet.PetName);
                        command.Parameters.AddWithValue("@Species", pet.Species);
                        command.Parameters.AddWithValue("@Breed", pet.Breed);
                        command.Parameters.AddWithValue("@Age", pet.Age);
                        command.Parameters.AddWithValue("@Gender", pet.Gender);
                        command.Parameters.AddWithValue("@AdoptionStatus", pet.AdoptionStatus);
                        command.Parameters.AddWithValue("@Personality", pet.Personality);
                        command.Parameters.Add("@PetImage", System.Data.SqlDbType.VarBinary).Value = imageData;

                        connection.Open();

                        pet.PetID = Convert.ToInt32(command.ExecuteScalar());

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving pet to database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public bool UpdatePet(Pet pet)
        {
            if (pet == null || pet.PetImage == null)
            {
                return false;
            }

            try
            {
                byte[] imageData;

                using (MemoryStream ms = new MemoryStream())
                {
                    pet.PetImage.Save(ms, ImageFormat.Png);
                    imageData = ms.ToArray();
                }

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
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

                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating pet in database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public bool DeletePet(int petID)
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    string query = "DELETE FROM Pets WHERE PetID = @PetID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PetID", petID);

                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting pet from database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public List<Pet> GetAllPets()
        {
            List<Pet> pets = new List<Pet>();

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT * FROM Pets";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Pet pet = new Pet();

                                pet.PetID = Convert.ToInt32(reader["PetID"]);
                                pet.PetName = reader["PetName"].ToString() ?? string.Empty;
                                pet.Species = reader["Species"].ToString() ?? string.Empty;
                                pet.Breed = reader["Breed"].ToString() ?? string.Empty;
                                pet.Age = Convert.ToInt32(reader["Age"]);
                                pet.Gender = reader["Gender"].ToString() ?? string.Empty;
                                pet.AdoptionStatus = reader["AdoptionStatus"].ToString() ?? string.Empty;
                                pet.Personality = reader["Personality"].ToString() ?? string.Empty;

                                byte[] imageData = (byte[])reader["PetImage"];

                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    pet.PetImage = new Bitmap(Image.FromStream(ms));
                                }

                                pets.Add(pet);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error retrieving pets from database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return pets;
        }

        public List<Pet> GetAvailablePets()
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
                string query = "SELECT COUNT(*) FROM dbo.Pets";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Gets the number of available pets directly from the database
        public int GetAvailablePetsCount()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM dbo.Pets WHERE AdoptionStatus = @AdoptionStatus";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AdoptionStatus", "Available");

                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }




        public List<Pet> SearchPets(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllPets();
            }

            searchTerm = searchTerm.Trim();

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
