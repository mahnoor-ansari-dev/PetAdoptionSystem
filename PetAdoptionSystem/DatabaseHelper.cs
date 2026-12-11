using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            @"Server=(localdb)\ProjectModels;Database=PawHavenDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed:\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

    }
}