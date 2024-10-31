using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public interface IRatingRepository
    {
        void UpsertRating(Rating rating);
        Rating GetUserRating(int userId, int animeId);
        decimal GetAverageRating(int animeId);
    }
}
