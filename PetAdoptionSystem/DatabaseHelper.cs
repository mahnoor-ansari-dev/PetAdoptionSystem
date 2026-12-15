using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    // A helper class responsible for establishing database connections.
    public static class DatabaseHelper
    {
        // Stores the connection details required to connect to the SQL Server database.
        private static string connectionString = //Private so other classes should not directly access or modify the connection string.
            @"Server=(localdb)\ProjectModels;Database=PawHavenDB;Integrated Security=True;TrustServerCertificate=True;";

        // Creates and returns a new SQL Server database connection.
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Checks whether the application can successfully connect to the database.
        public static bool TestConnection()
        {
            try //contains code that might cause an exception
            {
                // Creates a connection and automatically disposes it when the using block ends.
                using (SqlConnection connection = GetConnection())
                {
                    // Opens the connection to the database.
                    connection.Open();

                    // Returns true if the connection was successfully opened.
                    return true;
                }
            }
            catch (Exception ex) //handles the exception if one occurs. ex- contains information about the exception
            {

                // Displays an error message if the database connection fails.
                MessageBox.Show(
                    "Database connection failed:\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Returns false to indicate that the connection was unsuccessful.
                return false;
            }
        }

    }
}