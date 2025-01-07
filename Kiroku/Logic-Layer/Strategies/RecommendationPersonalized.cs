using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;

namespace Logic_Layer.Strategies
{
    public class RecommendationPersonalized : IRecommendationSystem
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IAnimeRepository _animeRepository;
        private readonly ICommentRepository _commentRepository;

        public RecommendationPersonalized(IRatingRepository ratingRepository, IAnimeRepository animeRepository, ICommentRepository commentRepository)
        {
            _ratingRepository = ratingRepository;
            _animeRepository = animeRepository;
            _commentRepository = commentRepository;
        }

        public List<Anime> GetRecommendationsForUser(int userId)
        {
            List<Rating> userRatings = _ratingRepository.GetRatingsByUser(userId);
            List<Rating> allRatings = _ratingRepository.GetAllRatings();

            List<int> similarUsers = CalculateUserSimilarities(userId, userRatings, allRatings);
            List<Anime> recommendedAnime = GetAnimeRecommendations(similarUsers, userRatings);

            List<Anime> topRecommendations = new List<Anime>();
            for (int i = 0; i < recommendedAnime.Count && i < 10; i++)
            {
                topRecommendations.Add(recommendedAnime[i]);
            }

            return topRecommendations;
        }

        private List<int> CalculateUserSimilarities(int userId, List<Rating> userRatings, List<Rating> allRatings)
        {
            var userRatingsDict = new Dictionary<int, decimal>();
            foreach (var rating in userRatings)
            {
                userRatingsDict[rating.Anime.ID] = rating.RatingScore;
            }

            var similarUsers = new List<int>();
            var similarityScores = new Dictionary<int, double>();

            //calculate the simular scores for every user except for the current user
            foreach (var rating in allRatings)
            {
                if (rating.User.ID == userId) continue;

                if (!similarityScores.ContainsKey(rating.User.ID))
                {
                    similarityScores[rating.User.ID] = 0.0;
                }

                var otherUserRatings = new Dictionary<int, decimal>();
                foreach (var r in allRatings)
                {
                    if (r.User.ID == rating.User.ID)
                    {
                        otherUserRatings[r.Anime.ID] = r.RatingScore;
                    }
                }

                double similarity = CalculateCosineSimilarity(userRatingsDict, otherUserRatings);
                if (similarity > 0)
                {
                    similarityScores[rating.User.ID] = similarity;
                }
            }

            foreach (var userIdScore in similarityScores)
            {
                if (userIdScore.Value > 0)
                {
                    similarUsers.Add(userIdScore.Key);
                }
            }

            similarUsers.Sort((a, b) => similarityScores[b].CompareTo(similarityScores[a]));
            return similarUsers;
        }

        //calculate how simulare the users are
        private double CalculateCosineSimilarity(Dictionary<int, decimal> userRatings, Dictionary<int, decimal> otherUserRatings)
        {
            var commonAnime = new List<int>();
            foreach (var animeId in userRatings.Keys)
            {
                if (otherUserRatings.ContainsKey(animeId))
                {
                    commonAnime.Add(animeId);
                }
            }

            if (commonAnime.Count == 0) return 0.0;

            double dotProduct = 0;
            double userMagnitude = 0;
            double otherMagnitude = 0;

            foreach (var animeId in commonAnime)
            {
                dotProduct += (double)userRatings[animeId] * (double)otherUserRatings[animeId];
            }

            foreach (var score in userRatings.Values)
            {
                userMagnitude += Math.Pow((double)score, 2);
            }

            foreach (var score in otherUserRatings.Values)
            {
                otherMagnitude += Math.Pow((double)score, 2);
            }

            userMagnitude = Math.Sqrt(userMagnitude);
            otherMagnitude = Math.Sqrt(otherMagnitude);

            return dotProduct / (userMagnitude * otherMagnitude);
        }

        private List<Anime> GetAnimeRecommendations(List<int> similarUserIds, List<Rating> userRatings)
        {
            List<Rating> similarUserRatings = _ratingRepository.GetRatingsByUsers(similarUserIds);
            var animeScores = new Dictionary<int, double>();

            foreach (var rating in similarUserRatings)
            {
                bool alreadyRated = false;
                foreach (var userRating in userRatings)
                {
                    if (userRating.Anime.ID == rating.Anime.ID)
                    {
                        alreadyRated = true;
                        break;
                    }
                }

                if (!alreadyRated)
                {
                    //asigns the rating as score for the anime
                    double score = (double)rating.RatingScore;
                    int commentCount = _commentRepository.GetCommentsByAnime(rating.Anime.ID).Count;
                    score += commentCount * 0.1;

                    if (animeScores.ContainsKey(rating.Anime.ID))
                    {
                        animeScores[rating.Anime.ID] += score;
                    }
                    else
                    {
                        animeScores[rating.Anime.ID] = score;
                    }
                }
            }

            var recommendedAnimeIds = new List<int>();
            foreach (var animeScore in animeScores)
            {
                recommendedAnimeIds.Add(animeScore.Key);
            }

            //sorts anime IDs by scores
            recommendedAnimeIds.Sort((a, b) => animeScores[b].CompareTo(animeScores[a]));

            var recommendedAnime = new List<Anime>();
            foreach (var animeId in recommendedAnimeIds)
            {
                Anime anime = _animeRepository.GetAnimeById(animeId);
                if (!recommendedAnime.Contains(anime))
                {
                    recommendedAnime.Add(anime);
                }
            }

            return recommendedAnime;
        }
    }
}
