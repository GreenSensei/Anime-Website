using System;
using System.Collections.Generic;
using System.Linq;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace TestProject
{
    public class FakeRatingRepository : IRatingRepository
    {
        private readonly List<Rating> _ratings;

        public FakeRatingRepository()
        {
            // Initialize with some fake data
            _ratings = new List<Rating>
            {
                new Rating(new User(1), new Anime(1), 5, DateTime.Now.AddDays(-10)),
                new Rating(new User(1), new Anime(2), 3, DateTime.Now.AddDays(-5)),
                new Rating(new User(2), new Anime(1), 4, DateTime.Now.AddDays(-7)),
                new Rating(new User(2), new Anime(3), 5, DateTime.Now.AddDays(-3)),
                new Rating(new User(3), new Anime(2), 2, DateTime.Now.AddDays(-1))
            };
        }

        public void UpsertRating(Rating rating)
        {
            var existingRating = _ratings.FirstOrDefault(r =>
                r.User.ID == rating.User.ID && r.Anime.ID == rating.Anime.ID);

            if (existingRating != null)
            {
                // Update existing rating
                existingRating.RatingScore = rating.RatingScore;
                existingRating.Created_At = rating.Created_At;
            }
            else
            {
                // Add new rating
                _ratings.Add(rating);
            }
        }

        public Rating GetUserRating(int userId, int animeId)
        {
            return _ratings.FirstOrDefault(r => r.User.ID == userId && r.Anime.ID == animeId);
        }

        public double GetAverageRating(int animeId)
        {
            var animeRatings = _ratings.Where(r => r.Anime.ID == animeId).ToList();
            if (!animeRatings.Any()) return 0.0;

            return (double)animeRatings.Average(r => r.RatingScore);
        }

        public List<Rating> GetRatingsByUser(int userId)
        {
            return _ratings.Where(r => r.User.ID == userId).ToList();
        }

        public List<Rating> GetAllRatings()
        {
            return new List<Rating>(_ratings);
        }

        public List<Rating> GetRatingsByUsers(List<int> userIds)
        {
            return _ratings.Where(r => userIds.Contains(r.User.ID)).ToList();
        }
    }
}
