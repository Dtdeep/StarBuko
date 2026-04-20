using MySql.Data.MySqlClient;

namespace StarBuko
{
    public static class DatabaseConnection
    {
        // Update this connection string with your MySQL credentials
        private static string _connectionString = "Server=localhost;Database=starbuko;User Id=root;Password=root;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}