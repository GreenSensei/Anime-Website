using System;
using System.Collections.Generic;
using System.Linq;
using Logic_Layer_Entity;
using TestProject;

namespace TestProject
{
    [TestClass]
    public class RatingRepositoryTests
    {
        private FakeRatingRepository _ratingRepository;

        [TestInitialize]
        public void Setup()
        {
            _ratingRepository = new FakeRatingRepository();
        }

        [TestMethod]
        public void GetUserRating_ShouldReturnCorrectRating()
        {
            // Arrange
            int userId = 1;
            int animeId = 1;

            // Act
            Rating rating = _ratingRepository.GetUserRating(userId, animeId);

            // Assert
            Assert.IsNotNull(rating);
            Assert.AreEqual(5, rating.RatingScore);
        }

        [TestMethod]
        public void UpsertRating_ShouldAddNewRating()
        {
            // Arrange
            var newRating = new Rating(new User(4), new Anime(3), 4, DateTime.Now);

            // Act
            _ratingRepository.UpsertRating(newRating);
            Rating rating = _ratingRepository.GetUserRating(4, 3);

            // Assert
            Assert.IsNotNull(rating);
            Assert.AreEqual(4, rating.RatingScore);
        }

        [TestMethod]
        public void UpsertRating_ShouldUpdateExistingRating()
        {
            // Arrange
            var updatedRating = new Rating(new User(1), new Anime(1), 4, DateTime.Now);

            // Act
            _ratingRepository.UpsertRating(updatedRating);
            Rating rating = _ratingRepository.GetUserRating(1, 1);

            // Assert
            Assert.IsNotNull(rating);
            Assert.AreEqual(4, rating.RatingScore);
        }

        [TestMethod]
        public void GetAverageRating_ShouldReturnCorrectAverage()
        {
            // Arrange
            int animeId = 1;

            // Act
            double averageRating = _ratingRepository.GetAverageRating(animeId);

            // Assert
            Assert.AreEqual(4.5, averageRating, 0.01);
        }

        [TestMethod]
        public void GetRatingsByUser_ShouldReturnCorrectRatings()
        {
            // Arrange
            int userId = 1;

            // Act
            List<Rating> ratings = _ratingRepository.GetRatingsByUser(userId);

            // Assert
            Assert.AreEqual(2, ratings.Count);
        }

        [TestMethod]
        public void GetAllRatings_ShouldReturnAllRatings()
        {
            // Act
            List<Rating> ratings = _ratingRepository.GetAllRatings();

            // Assert
            Assert.IsNotNull(ratings);
            Assert.IsTrue(ratings.Count > 0);
        }

        [TestMethod]
        public void GetRatingsByUsers_ShouldReturnRatingsForSpecificUsers()
        {
            // Arrange
            var userIds = new List<int> { 1, 2 };

            // Act
            List<Rating> ratings = _ratingRepository.GetRatingsByUsers(userIds);

            // Assert
            Assert.IsNotNull(ratings);
            Assert.IsTrue(ratings.All(r => userIds.Contains(r.User.ID)));
        }
    }
}
