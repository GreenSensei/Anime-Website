using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;

namespace Logic_Layer.Strategies
{
    public class RecommendationPopularity : IRecommendationSystem
    {
        private readonly IAnimeRepository _animeRepository;
        private readonly IRatingRepository _ratingRepository;

        public RecommendationPopularity(IAnimeRepository animeRepository, IRatingRepository ratingRepository)
        {
            _animeRepository = animeRepository;
            _ratingRepository = ratingRepository;
        }

        public List<Anime> GetRecommendationsForUser(int userId)
        {
            List<Anime> allAnime = _animeRepository.GetAllAnime();

            Dictionary<Anime, double> animeRatings = new Dictionary<Anime, double>();

            foreach (var anime in allAnime)
            {
                double averageRating = _ratingRepository.GetAverageRating(anime.ID);
                animeRatings[anime] = averageRating;
            }

            List<Anime> topRatedAnime = new List<Anime>(
                animeRatings
                .OrderByDescending(kvp => kvp.Value)
                .Take(10)
                .Select(kvp => kvp.Key)
            );

            return topRatedAnime;
        }
    }
}
