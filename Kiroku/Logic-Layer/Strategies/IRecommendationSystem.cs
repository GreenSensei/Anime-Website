using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logic_Layer_Entity;

namespace Logic_Layer.Strategies
{
    public interface IRecommendationSystem
    {
        List<Anime> GetRecommendationsForUser(int userId);
    }
}
