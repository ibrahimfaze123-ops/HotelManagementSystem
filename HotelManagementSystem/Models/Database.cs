
using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Models
{
    public class Database
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\ProjectModels;Initial Catalog=SunHotelDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
