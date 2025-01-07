using Data_Access_Layer;
using Logic_Layer.Strategies;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;

namespace Logic_Layer
{
    public class RecommendationStrategyFactory
    {
        private readonly IAnimeRepository _animeRepository;
        private readonly IRatingRepository _ratingRepository;
        private readonly ICommentRepository _commentRepository;

        public RecommendationStrategyFactory(IAnimeRepository animeRepository, IRatingRepository ratingRepository, ICommentRepository commentRepository){
            _animeRepository = animeRepository;
            _ratingRepository = ratingRepository;
            _commentRepository = commentRepository;
        }

        public IRecommendationSystem GetRecommendationStrategy(string strategyType)
        {
            switch (strategyType.ToLower())
            {
                case "popularity":
                    return new RecommendationPopularity(_animeRepository, _ratingRepository);

                case "personalized":
                    return new RecommendationPersonalized(
                        _ratingRepository,
                        _animeRepository,
                        _commentRepository);

                default:
                    throw new ArgumentException("Invalid strategy type");
            }
        }
    }
}
