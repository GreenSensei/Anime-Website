using Logic_Layer_Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public class RatingRepository : IRatingRepository
    {
        private readonly string _connectionString;

        public RatingRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void UpsertRating(Rating rating)
        {
            string selectQuery = "SELECT COUNT(id) FROM ratings WHERE user_id = @UserId AND anime_id = @AnimeId";
            string insertQuery = "INSERT INTO ratings (user_id, anime_id, rating_value, created_at) VALUES (@UserId, @AnimeId, @RatingScore, @CreatedAt)";
            string updateQuery = "UPDATE ratings SET rating_value = @RatingScore, created_at = @CreatedAt WHERE user_id = @UserId AND anime_id = @AnimeId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@UserId", rating.User.ID);
                    selectCommand.Parameters.AddWithValue("@AnimeId", rating.Anime.ID);

                    int count = (int)selectCommand.ExecuteScalar();

                    if (count >= 1)
                    {
                        using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@UserId", rating.User.ID);
                            updateCommand.Parameters.AddWithValue("@AnimeId", rating.Anime.ID);
                            updateCommand.Parameters.AddWithValue("@RatingScore", rating.RatingScore);
                            updateCommand.Parameters.AddWithValue("@CreatedAt", rating.Created_At);

                            updateCommand.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@UserId", rating.User.ID);
                            insertCommand.Parameters.AddWithValue("@AnimeId", rating.Anime.ID);
                            insertCommand.Parameters.AddWithValue("@RatingScore", rating.RatingScore);
                            insertCommand.Parameters.AddWithValue("@CreatedAt", rating.Created_At);

                            insertCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public Rating GetUserRating(int userId, int animeId)
        {
            string query = "SELECT rating_value, created_at FROM ratings WHERE user_id = @UserId AND anime_id = @AnimeId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@AnimeId", animeId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Rating(
                                new User(userId), 
                                new Anime(animeId), 
                                reader.GetInt32(0), 
                                reader.GetDateTime(1) 
                            );
                        }
                    }
                }
            }

            return null;
        }

        public decimal GetAverageRating(int animeId)
        {
            decimal averageRating = 0;

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "SELECT AVG(CAST(rating_value as FLOAT)) FROM ratings WHERE anime_id = @AnimeId";
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@AnimeId", animeId);

                connection.Open();
                var result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    averageRating = Convert.ToDecimal(result);
                }
            }

            return averageRating;
        }

        public List<Rating> GetRatingsByUser(int userId)
        {
            string query = "SELECT anime_id, rating_value, created_at FROM ratings WHERE user_id = @UserId";
            var ratings = new List<Rating>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int animeId = reader.GetInt32(0);
                            int ratingValue = reader.GetInt32(1);
                            DateTime createdAt = reader.GetDateTime(2);

                            var rating = new Rating(
                                new User(userId),
                                new Anime(animeId),
                                ratingValue,
                                createdAt
                            );

                            ratings.Add(rating);
                        }
                    }
                }
            }

            return ratings;
        }

        public List<Rating> GetAllRatings()
        {
            string query = "SELECT user_id, anime_id, rating_value, created_at FROM ratings";
            var ratings = new List<Rating>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            int animeId = reader.GetInt32(1);
                            int ratingValue = reader.GetInt32(2);
                            DateTime createdAt = reader.GetDateTime(3);

                            var rating = new Rating(
                                new User(userId),
                                new Anime(animeId),
                                ratingValue,
                                createdAt
                            );

                            ratings.Add(rating);
                        }
                    }
                }
            }

            return ratings;
        }

        public List<Rating> GetRatingsByUsers(List<int> userIds)
        {
            var ratings = new List<Rating>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                foreach (int userId in userIds)
                {
                    string query = "SELECT user_id, anime_id, rating_value, created_at FROM ratings WHERE user_id = @UserId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int animeId = reader.GetInt32(1);
                                int ratingValue = reader.GetInt32(2);
                                DateTime createdAt = reader.GetDateTime(3);

                                var rating = new Rating(
                                    new User(userId),
                                    new Anime(animeId),
                                    ratingValue,
                                    createdAt
                                );

                                ratings.Add(rating);
                            }
                        }
                    }
                }
            }

            return ratings;
        }

    }
}
