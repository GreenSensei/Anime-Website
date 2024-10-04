using Logic_Layer_Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public User Login(string username, string password)
        {
            User user = null;
            try
            {
                using (SqlConnection conn = new(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Users WHERE UserName = @UserName AND Password = @Password";

                    using (SqlCommand cmd = new(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserName", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User(
                                    (int)reader["ID"],
                                    reader["Name"].ToString(),
                                    reader["Email"].ToString(),
                                    reader["Username"].ToString(),
                                    reader["Password"].ToString()
                                );
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return user;
        }

        public User GetUserById(int id)
        {
            User user = null;
            string query = "SELECT * FROM dbo.Users WHERE ID = @id";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User(
                                id: reader.GetInt32(0),          // ID
                                name: reader.GetString(1),        // Name
                                email: reader.GetString(2),       // Email
                                username: reader.GetString(3),    // Username
                                password: reader.GetString(4)     // Password (hashed)
                            );
                        }
                    }
                }
            }

            return user;
        }

        public void AddUser(User user)
        {
            string query = "INSERT INTO dbo.Users (Name, Email, Username, Password) VALUES (@name, @email, @username, @password)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@name", user.Name);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password", user.Password); // Assuming password is already hashed

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUser(User user)
        {
            string query = "UPDATE dbo.Users SET Name = @name, Email = @email, Username = @username WHERE ID = @id";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@name", user.Name);
                cmd.Parameters.AddWithValue("@id", user.ID);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@username", user.Username);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
