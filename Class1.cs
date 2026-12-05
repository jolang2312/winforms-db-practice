using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public class Koneksi
    {
        private static string connectionString =
            @"Server=localhost;Database=perpustakaan;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}