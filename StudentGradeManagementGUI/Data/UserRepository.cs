using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace StudentGradeManagementGUI.Data
{
    public class UserRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        // CHECK WHETHER A USERNAME IS ALREADY TAKEN
        public bool UserExists(string username)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // CREATE USER
        public void AddUser(string username, string password)
        {
            byte[] salt = PasswordHelper.GenerateSalt();
            byte[] hash = PasswordHelper.HashPassword(password, salt);

            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "INSERT INTO Users (Username, PasswordHash, PasswordSalt) VALUES (@Username, @PasswordHash, @PasswordSalt)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    command.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 32).Value = hash;
                    command.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 16).Value = salt;
                    command.ExecuteNonQuery();
                }
            }
        }

        // VALIDATE LOGIN
        public bool ValidateUser(string username, string password)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "SELECT PasswordHash, PasswordSalt FROM Users WHERE Username = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            byte[] storedHash = (byte[])reader["PasswordHash"];
                            byte[] storedSalt = (byte[])reader["PasswordSalt"];

                            byte[] enteredHash = PasswordHelper.HashPassword(password, storedSalt);

                            return CryptographicOperations.FixedTimeEquals(storedHash, enteredHash);
                        }
                    }
                }
            }

            return false;
        }
    }
}
