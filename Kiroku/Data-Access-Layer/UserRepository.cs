using Logic_Layer_Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public class UserRepository : IUserRepository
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
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM Users WHERE UserName = @UserName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserName", username);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User(
                                    (int)reader["ID"],
                                    reader["Name"].ToString(),
                                    reader["Email"].ToString(),
                                    reader["Username"].ToString(),
                                    reader["Password"].ToString(),
                                    (bool)reader["IsArchived"]
                                );

                                if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
                                {
                                    return null;
                                }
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

        public bool CreateUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Check if the username already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", user.Username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        // Username already exists
                        return false;
                    }
                }

                // Proceed with user creation if username is unique
                string query = "INSERT INTO Users (Name, Email, Username, Password, IsArchived) VALUES (@Name, @Email, @Username, @Password, @IsArchived)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@Password", BCrypt.Net.BCrypt.HashPassword(user.Password));
                    cmd.Parameters.AddWithValue("@IsArchived", false);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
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
                                password: reader.GetString(4),     // Password (hashed)
                                isArchived: (bool)reader["IsArchived"]
                            );
                        }
                    }
                }
            }

            return user;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            string query = "SELECT * FROM dbo.Users";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var user = new User(
                                id: reader.GetInt32(0),          // ID
                                name: reader.GetString(1),       // Name
                                email: reader.GetString(2),      // Email
                                username: reader.GetString(3),   // Username
                                password: reader.GetString(4),    // Password
                                isArchived: (bool)reader["IsArchived"]

                            );

                            users.Add(user);
                        }
                    }
                }
            }

            return users;
        }

        public List<User> SearchUsers(string searchTerm)
        {
            var users = new List<User>();
            string query = @"
        SELECT * FROM dbo.Users
        WHERE Name LIKE @searchTerm OR
              Email LIKE @searchTerm OR
              Username LIKE @searchTerm";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var user = new User(
                                id: reader.GetInt32(0),          // ID
                                name: reader.GetString(1),       // Name
                                email: reader.GetString(2),      // Email
                                username: reader.GetString(3),   // Username
                                password: reader.GetString(4),    // Password
                                isArchived: (bool)reader["IsArchived"]
                            );

                            users.Add(user);
                        }
                    }
                }
            }

            return users;
        }

        public void ArchiveUser(int userId)
        {
            string query = "UPDATE Users SET IsArchived = 1 WHERE ID = @id";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
                    command.ExecuteNonQuery();
                }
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
