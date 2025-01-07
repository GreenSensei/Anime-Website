using Logic_Layer.Strategies;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public class RecommendationService
    {
        private readonly RecommendationStrategyFactory _strategyFactory;
        private IRecommendationSystem _recommendationSystem;

        public RecommendationService(RecommendationStrategyFactory strategyFactory)
        {
            _strategyFactory = strategyFactory;
        }

        public void GetStrategy(string strategyType)
        {
            _recommendationSystem = _strategyFactory.GetRecommendationStrategy(strategyType);
        }
        public List<Anime> GetRecommendationsForUser(int userId)
        {
            if (_recommendationSystem == null)
            {
                throw new InvalidOperationException("Recommendation strategy is not set. Please set a strategy first.");
            }

            return _recommendationSystem.GetRecommendationsForUser(userId);
        }
    }
}
