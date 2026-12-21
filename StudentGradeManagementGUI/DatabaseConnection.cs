using Microsoft.Data.SqlClient;

namespace StudentGradeManagementGUI
{
    public class DatabaseConnection
    {
        private string connectionString =@"Data Source=.\SQLEXPRESS;Initial Catalog=StudentGradeDB;Integrated Security=True;TrustServerCertificate=True;";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
