using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Logic_Layer
{
    public class RecommendationService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IAnimeRepository _animeRepository;
        private readonly ICommentRepository _commentRepository;

        public RecommendationService(IRatingRepository ratingRepository, IAnimeRepository animeRepository, ICommentRepository commentRepository)
        {
            _ratingRepository = ratingRepository;
            _animeRepository = animeRepository;
            _commentRepository = commentRepository;
        }

        public List<Anime> GetRecommendationsForUser(int userId)
        {
            List<Rating> userRatings = _ratingRepository.GetRatingsByUser(userId);
            List<Rating> allRatings = _ratingRepository.GetAllRatings();

            var similarUsers = CalculateUserSimilarities(userId, userRatings, allRatings);
            List<Anime> recommendedAnime = GetAnimeRecommendations(similarUsers, userRatings);

            // Limit to 10 recommendations
            return recommendedAnime.Take(10).ToList();  // Take only the first 10 recommendations
        }

        private List<int> CalculateUserSimilarities(int userId, List<Rating> userRatings, List<Rating> allRatings)
        {
            var userRatingsDict = userRatings.ToDictionary(r => r.Anime.ID, r => r.RatingScore);
            
            // Calculate similarities between the current user and others
            var similarUsers = allRatings
                .Where(r => r.User.ID != userId) // Exclude the current user
                .GroupBy(r => r.User.ID)
                .Select(g =>
                {
                    var otherUserRatings = g.ToDictionary(r => r.Anime.ID, r => r.RatingScore);
                    double similarity = CalculateCosineSimilarity(userRatingsDict, otherUserRatings);
                    return new { UserId = g.Key, Similarity = similarity };
                })
                .Where(x => x.Similarity > 0) // Only consider similar users
                .OrderByDescending(x => x.Similarity) // Sort by similarity
                .ToList();

            return similarUsers.Select(s => s.UserId).ToList(); // Return similar user ids
        }

        private double CalculateCosineSimilarity(Dictionary<int, decimal> userRatings, Dictionary<int, decimal> otherUserRatings)
        {
            var commonAnime = userRatings.Keys.Intersect(otherUserRatings.Keys).ToList();

            if (!commonAnime.Any()) return 0.0;

            // Convert decimals to ints (you can use rounding or truncation)
            var userRatingsInt = userRatings.ToDictionary(k => k.Key, v => (int)v.Value);
            var otherUserRatingsInt = otherUserRatings.ToDictionary(k => k.Key, v => (int)v.Value);

            double dotProduct = commonAnime.Sum(a => userRatingsInt[a] * otherUserRatingsInt[a]);
            double userMagnitude = Math.Sqrt(userRatingsInt.Values.Sum(v => v * v));
            double otherMagnitude = Math.Sqrt(otherUserRatingsInt.Values.Sum(v => v * v));

            return dotProduct / (userMagnitude * otherMagnitude);
        }


        private List<Anime> GetAnimeRecommendations(List<int> similarUserIds, List<Rating> userRatings)
        {
            var similarUserRatings = _ratingRepository.GetRatingsByUsers(similarUserIds);

            // Create a dictionary to store anime recommendations with their scores
            var animeScores = new Dictionary<int, double>();

            foreach (var rating in similarUserRatings)
            {
                if (!userRatings.Any(ur => ur.Anime.ID == rating.Anime.ID)) // Check if the user hasn't already rated this anime
                {
                    double score = (double)rating.RatingScore;
                    // Increase score based on the number of comments for the anime
                    int commentCount = _commentRepository.GetCommentsByAnime(rating.Anime.ID).Count;
                    score += commentCount * 0.1; // Adjust the weight of comments as needed

                    if (animeScores.ContainsKey(rating.Anime.ID))
                    {
                        animeScores[rating.Anime.ID] += score; // Sum up scores for the same anime
                    }
                    else
                    {
                        animeScores[rating.Anime.ID] = score;
                    }
                }
            }

            // Sort by the highest scores first
            var recommendedAnimeIds = animeScores.OrderByDescending(x => x.Value)
                                                 .Select(x => x.Key)
                                                 .ToList();

            // Retrieve the anime objects for the top recommended anime
            List<Anime> recommendedAnime = recommendedAnimeIds
                .Select(animeId => _animeRepository.GetAnimeById(animeId))
                .Distinct()
                .ToList();

            return recommendedAnime;
        }
    }
}
