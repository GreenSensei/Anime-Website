using Logic_Layer_Entity;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Data_Access_Layer
{
    public class CommentRepository : ICommentRepository
    {
        private readonly string _connectionString;
        private readonly IUserRepository _userRepository;
        private readonly IAnimeRepository _animeRepository;

        public CommentRepository(string connectionString, IUserRepository userRepository, IAnimeRepository animeRepository)
        {
            _connectionString = connectionString;
            _userRepository = userRepository;
            _animeRepository = animeRepository;
        }

        public List<Comment> GetAllComments()
        {
            var comments = new List<Comment>();
            var query = "SELECT * FROM Comments WHERE IsArchived = 0";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var comment = MapReaderToComment(reader);
                            comments.Add(comment);
                        }
                    }
                }
            }

            return comments;
        }

        public void AddComment(Comment comment)
        {
            var query = @"
                INSERT INTO Comments (user_id, anime_id, comment_text, created_at, IsArchived) 
                VALUES (@user_id, @anime_id, @comment_text, @created_at, @IsArchived)";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user_id", comment.User.ID);
                    command.Parameters.AddWithValue("@anime_id", comment.Anime.ID);
                    command.Parameters.AddWithValue("@comment_text", comment.Comment_Text);
                    command.Parameters.AddWithValue("@created_at", comment.Created_At);
                    command.Parameters.AddWithValue("@IsArchived", false);

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Comment> GetCommentsByAnime(int animeId)
        {
            var comments = new List<Comment>();
            var query = "SELECT * FROM Comments WHERE anime_id = @anime_id AND IsArchived = 0";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@anime_id", animeId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var comment = MapReaderToComment(reader);
                            comments.Add(comment);
                        }
                    }
                }
            }

            return comments;
        }

        public void DeleteComment(int commentId)
        {
            var query = "DELETE FROM Comments WHERE id = @id";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", commentId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Comment GetCommentById(int commentId)
        {
            Comment comment = null;
            var query = "SELECT * FROM Comments WHERE id = @id";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", commentId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            comment = MapReaderToComment(reader);
                        }
                    }
                }
            }

            return comment;
        }

        public void ArchiveComment(int commentId)
        {
            var query = @"
                UPDATE Comments
                SET IsArchived = 1
                WHERE id = @id";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", commentId);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        throw new Exception("No comment found with the provided ID.");
                    }
                }
            }
        }

        public int GetCommentCountByUserId(int userId)
        {
            string query = "SELECT COUNT(*) FROM Comments WHERE user_id = @UserID";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);

                    return (int)command.ExecuteScalar();
                }
            }
        }

        private Comment MapReaderToComment(SqlDataReader reader)
        {
            int commentId = reader.GetInt32(0);
            int userId = reader.GetInt32(1);
            int animeId = reader.GetInt32(2);
            string commentText = reader.GetString(3);
            DateTime createdAt = reader.GetDateTime(4);
            bool isarchived = reader.GetBoolean(5);

            User user = _userRepository.GetUserById(userId);
            Anime anime = _animeRepository.GetAnimeById(animeId);

            return new Comment(commentId, user, anime, commentText, createdAt, isarchived);
        }
    }
}
