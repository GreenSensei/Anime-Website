using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public class RatingService
    {
        private readonly RatingRepository _ratingRepository;

        public RatingService(string connectionString)
        {
            _ratingRepository = new RatingRepository(connectionString);
        }

        public void AddOrUpdateRating(Rating rating)
        {
            _ratingRepository.UpsertRating(rating);
        }

        public decimal GetAverageRating(int animeId)
        {
            return _ratingRepository.GetAverageRating(animeId);
        }

        public Rating GetUserRating(int userId, int animeId)
        {
            return _ratingRepository.GetUserRating(userId, animeId);
        }
    }
}
