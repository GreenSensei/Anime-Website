using System;
using System.Collections.Generic;
using System.Linq;
using Logic_Layer_Entity;
using TestProject;

namespace TestProject
{
    [TestClass]
    public class UserRepositoryTests
    {
        private FakeUserRepository _userRepository;

        [TestInitialize]
        public void SetUp()
        {
            _userRepository = new FakeUserRepository();
        }

        [TestMethod]
        public void Login_ShouldReturnUser_WhenCredentialsAreCorrect()
        {
            // Arrange
            string username = "johndoe";
            string password = "password123";

            // Act
            var user = _userRepository.Login(username, password);

            // Assert
            Assert.IsNotNull(user);
            Assert.AreEqual(username, user.Username);
        }

        [TestMethod]
        public void Login_ShouldReturnNull_WhenPasswordIsIncorrect()
        {
            // Arrange
            string username = "johndoe";
            string password = "wrongpassword";

            // Act
            var user = _userRepository.Login(username, password);

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public void CreateUser_ShouldAddNewUser_WhenUsernameIsUnique()
        {
            // Arrange
            var newUser = new User(0, "New User", "newuser@example.com", "newuser", "newpassword", false);

            // Act
            var result = _userRepository.CreateUser(newUser);

            // Assert
            Assert.IsTrue(result);
            var createdUser = _userRepository.Login("newuser", "newpassword");
            Assert.IsNotNull(createdUser);
            Assert.AreEqual("New User", createdUser.Name);
        }

        [TestMethod]
        public void CreateUser_ShouldReturnFalse_WhenUsernameIsNotUnique()
        {
            // Arrange
            var newUser = new User(0, "Duplicate User", "duplicate@example.com", "johndoe", "password123", false);

            // Act
            var result = _userRepository.CreateUser(newUser);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetUserById_ShouldReturnCorrectUser()
        {
            // Arrange
            int userId = 1;

            // Act
            var user = _userRepository.GetUserById(userId);

            // Assert
            Assert.IsNotNull(user);
            Assert.AreEqual("John Doe", user.Name);
        }

        [TestMethod]
        public void GetUserById_ShouldReturnNull_WhenUserDoesNotExist()
        {
            // Arrange
            int userId = 999;

            // Act
            var user = _userRepository.GetUserById(userId);

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public void UpdateUser_ShouldModifyExistingUserDetails()
        {
            // Arrange
            var updatedUser = new User(1, "John Updated", "updated@example.com", "johndoe", "password123", false);

            // Act
            _userRepository.UpdateUser(updatedUser);

            // Assert
            var user = _userRepository.GetUserById(1);
            Assert.IsNotNull(user);
            Assert.AreEqual("John Updated", user.Name);
            Assert.AreEqual("updated@example.com", user.Email);
        }

        [TestMethod]
        public void GetAllUsers_ShouldReturnAllUsers()
        {
            // Act
            var users = _userRepository.GetAllUsers();

            // Assert
            Assert.IsNotNull(users);
            Assert.AreEqual(3, users.Count); // Initial list has 3 users.
        }

        [TestMethod]
        public void SearchUsers_ShouldReturnMatchingUsers_WhenTermMatches()
        {
            // Arrange
            string searchTerm = "john";

            // Act
            var results = _userRepository.SearchUsers(searchTerm);

            // Assert
            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count > 0);
            Assert.IsTrue(results.Any(u => u.Name.Contains("John", StringComparison.OrdinalIgnoreCase)));
        }

        [TestMethod]
        public void SearchUsers_ShouldReturnEmptyList_WhenNoMatch()
        {
            // Arrange
            string searchTerm = "nonexistent";

            // Act
            var results = _userRepository.SearchUsers(searchTerm);

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void ArchiveUser_ShouldMarkUserAsArchived()
        {
            // Arrange
            int userId = 1;

            // Act
            _userRepository.ArchiveUser(userId);

            // Assert
            var user = _userRepository.GetUserById(userId);
            Assert.IsNotNull(user);
            Assert.IsTrue(user.IsArchived);
        }

        [TestMethod]
        public void ArchiveUser_ShouldDoNothing_WhenUserNotFound()
        {
            // Arrange
            int userId = 999;

            // Act
            _userRepository.ArchiveUser(userId);

            // Assert
            var user = _userRepository.GetUserById(userId);
            Assert.IsNull(user); // User doesn't exist, so nothing should happen.
        }
    }
}
