using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer_Entity
{
    public class Rating
    {
        public Rating(User user, Anime anime, decimal ratingscore, DateTime created_at)
        {
            User = user;
            Anime = anime;
            RatingScore = ratingscore;
            Created_At = created_at;
        }

        private User _user;
        private Anime _anime;
        private decimal _rating_score;
        private DateTime _created_at;

        public User User
        {
            get { return _user; }
            set { _user = value; }
        }

        public Anime Anime
        {
            get { return _anime; }
            set { _anime = value; }
        }

        public decimal RatingScore
        {
            get { return _rating_score; }
            set { _rating_score = value; }
        }

        public DateTime Created_At
        {
            get { return _created_at; }
            set { _created_at = value; }
        }
    }
}
