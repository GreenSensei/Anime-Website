using System;
using System.Collections.Generic;
using System.Linq;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace TestProject
{
    public class FakeUserRepository : IUserRepository
    {
        private readonly List<User> _users;

        public FakeUserRepository()
        {
            _users = new List<User>
            {
                new User(1, "John Doe", "johndoe@example.com", "johndoe", BCrypt.Net.BCrypt.HashPassword("password123"), false),
                new User(2, "Jane Smith", "janesmith@example.com", "janesmith", BCrypt.Net.BCrypt.HashPassword("mypassword"), false),
                new User(3, "Alice Johnson", "alicej@example.com", "alicej", BCrypt.Net.BCrypt.HashPassword("securepass"), false),
            };
        }

        public User Login(string username, string password)
        {
            // Find the user by username
            var user = _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            // Verify password
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }

            return null;
        }

        public bool CreateUser(User user)
        {
            // Check for unique username
            if (_users.Any(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            // Assign a new unique ID and add the user to the list
            int newId = _users.Any() ? _users.Max(u => u.ID) + 1 : 1;
            var newUser = new User(newId, user.Name, user.Email, user.Username, BCrypt.Net.BCrypt.HashPassword(user.Password), false);
            _users.Add(newUser);

            return true;
        }

        public User GetUserById(int id)
        {
            // Find the user by ID
            return _users.FirstOrDefault(u => u.ID == id);
        }

        public void UpdateUser(User user)
        {
            // Find the user by ID
            var existingUser = _users.FirstOrDefault(u => u.ID == user.ID);

            if (existingUser != null)
            {
                // Update user details
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.Username = user.Username;
            }
        }

        public List<User> GetAllUsers()
        {
            return _users.ToList();
        }


        public List<User> SearchUsers(string searchTerm)
        {
            return _users.Where(u =>
                u.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void ArchiveUser(int userId)
        {
            var user = _users.FirstOrDefault(u => u.ID == userId);
            if (user != null)
            {
                user.IsArchived = true;
            }
        }
    }
}
