using System.Data.SqlClient;

namespace HastaneOtomasyon
{
    internal class Database
    {
        // sql bağlantı cümlesi
        private static string connectionString =
            "Server=localhost; Database=HastaneDB; Integrated Security=True;";

        // Bağlantıyı veren fonksiyon
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
