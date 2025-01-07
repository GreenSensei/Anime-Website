using System;
using System.Collections.Generic;
using System.Linq;
using TestProject;
using Logic_Layer_Entity;
using Logic_Layer.Strategies;

namespace Logic_Layer.Tests
{
    [TestClass]
    public class RecommendationServiceTests
    {
        private FakeUserRepository _userRepo;
        private FakeAnimeRepository _animeRepo;
        private FakeRatingRepository _ratingRepo;
        private FakeCommentRepository _commentRepo;
        private RecommendationPersonalized _recommendationService;

        [TestInitialize]
        public void Setup()
        {
            _userRepo = new FakeUserRepository();
            _animeRepo = new FakeAnimeRepository();
            _ratingRepo = new FakeRatingRepository();
            _commentRepo = new FakeCommentRepository(_userRepo, _animeRepo);

            _recommendationService = new RecommendationPersonalized(
                _ratingRepo,
                _animeRepo,
                _commentRepo
            );
        }

        [TestMethod]
        public void GetRecommendationsForUser_ReturnsMaxTenRecommendations()
        {
            // Act
            var recommendations = _recommendationService.GetRecommendationsForUser(1);

            // Assert
            Assert.IsNotNull(recommendations);
            Assert.IsTrue(recommendations.Count <= 10);
        }

        [TestMethod]
        public void GetRecommendationsForUser_ExcludesAlreadyRatedAnime()
        {
            // Arrange
            var user1RatedAnimeIds = _ratingRepo.GetRatingsByUser(1)
                .Select(r => r.Anime.ID)
                .ToList();

            // Act
            var recommendations = _recommendationService.GetRecommendationsForUser(1);

            // Assert
            Assert.IsNotNull(recommendations);
            Assert.IsFalse(recommendations.Any(a => user1RatedAnimeIds.Contains(a.ID)),
                "Recommendations should not include already rated anime");
        }

        [TestMethod]
        public void GetRecommendationsForUser_ConsidersUserSimilarity()
        {
            // Arrange
            // Add some similar ratings between user 1 and 3
            var anime4 = _animeRepo.GetAnimeById(4);
            var anime5 = _animeRepo.GetAnimeById(5);
            var user1 = _userRepo.GetUserById(1);
            var user3 = _userRepo.GetUserById(3);

            _ratingRepo.UpsertRating(new Rating(user1, anime4, 5, System.DateTime.Now));
            _ratingRepo.UpsertRating(new Rating(user3, anime4, 5, System.DateTime.Now));
            _ratingRepo.UpsertRating(new Rating(user3, anime5, 5, System.DateTime.Now));

            // Act
            var recommendations = _recommendationService.GetRecommendationsForUser(1);

            // Assert
            // User 3 rated anime5 highly, so it should be recommended to user 1
            Assert.IsTrue(recommendations.Any(a => a.ID == anime5.ID));
        }

        [TestMethod]
        public void GetRecommendationsForUser_ConsidersComments()
        {
            // Arrange
            // Add ratings and comments to create a scenario where comment count affects ranking
            var anime6 = _animeRepo.GetAnimeById(6);
            var anime7 = _animeRepo.GetAnimeById(7);
            var user2 = _userRepo.GetUserById(2);

            // Same rating but different comment counts
            _ratingRepo.UpsertRating(new Rating(user2, anime6, 4, System.DateTime.Now));
            _ratingRepo.UpsertRating(new Rating(user2, anime7, 4, System.DateTime.Now));

            // Add more comments to anime6
            _commentRepo.AddComment(new Comment(0, user2, anime6, "Great!", System.DateTime.Now, false));
            _commentRepo.AddComment(new Comment(0, user2, anime6, "Amazing!", System.DateTime.Now, false));

            // Act
            var recommendations = _recommendationService.GetRecommendationsForUser(1);

            // Assert
            // Find positions of both anime in recommendations
            var anime6Position = recommendations.FindIndex(a => a.ID == anime6.ID);
            var anime7Position = recommendations.FindIndex(a => a.ID == anime7.ID);

            // If both anime are in recommendations, anime6 should be ranked higher (lower index)
            // due to more comments
            if (anime6Position != -1 && anime7Position != -1)
            {
                Assert.IsTrue(anime6Position < anime7Position);
            }
        }

        [TestMethod]
        public void GetRecommendationsForUser_HandlesUserWithNoRatings()
        {
            // Arrange
            var newUser = new User(999, "New User", "new@test.com", "newuser", "password", false);
            _userRepo.CreateUser(newUser);

            // Act
            var recommendations = _recommendationService.GetRecommendationsForUser(newUser.ID);

            // Assert
            Assert.IsNotNull(recommendations);
            Assert.IsTrue(recommendations.Count > 0);
        }

        [TestMethod]
        public void GetRecommendationsForUser_WithHighlyRatedAnime_ReturnsQualityRecommendations()
        {
            // Arrange
            var user1 = _userRepo.GetUserById(1);
            var anime1 = _animeRepo.GetAnimeById(1);
            var anime2 = _animeRepo.GetAnimeById(2);

            // Add high ratings for specific anime
            _ratingRepo.UpsertRating(new Rating(user1, anime1, 5, System.DateTime.Now));
            _ratingRepo.UpsertRating(new Rating(user1, anime2, 5, System.DateTime.Now));

            // Act
            var recommendations = _recommendationService.GetRecommendationsForUser(1);

            // Assert
            Assert.IsNotNull(recommendations);
            Assert.IsTrue(recommendations.Count > 0);

            // Verify that recommended anime have some similarity to the highly rated ones
            // (e.g., same genre/demographic)
            var recommendedShonen = recommendations.Any(a => a.Demographic == "Shonen");
            Assert.IsTrue(recommendedShonen, "Should recommend anime with similar demographics");
        }
    }
}