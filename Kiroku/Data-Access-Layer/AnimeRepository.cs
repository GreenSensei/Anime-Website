using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Logic_Layer_Entity;
using Microsoft.Data.SqlClient;

namespace Data_Access_Layer
{
    public class AnimeRepository : IAnimeRepository
    {
        private readonly string _connectionString;

        public AnimeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Anime> GetTopAnimeRecommendations()
        {
            List<Anime> animeList = new List<Anime>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
            SELECT TOP 10 ID, Title, Description, Episodes, Status, Aired, Demographic, Image
            FROM dbo.Animes
            WHERE Archived = 0
            ORDER BY ID ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var anime = new Anime(
                                id: reader.GetInt32(0),            // ID
                                title: reader.GetString(1),        // Title
                                description: reader.GetString(2),  // Description
                                episodes: reader.GetInt32(3),      // Episodes
                                status: reader.GetString(4),       // Status
                                aired: reader.GetString(5),        // Aired
                                demographic: reader.GetString(6),  // Demographic
                                image: reader.GetString(7)         // Image
                            );

                            animeList.Add(anime);
                        }
                    }
                }
            }

            return animeList;
        }

        public async Task<List<Anime>> SearchAnimesAsync(string searchTerm)
        {
            var animes = new List<Anime>();

            var query = "SELECT * FROM dbo.Animes WHERE Title LIKE @searchTerm AND Archived = 0";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var anime = new Anime(
                                id: reader.GetInt32(0),            // ID
                                title: reader.GetString(1),        // Title
                                description: reader.GetString(2),  // Description
                                episodes: reader.GetInt32(3),      // Episodes
                                status: reader.GetString(4),       // Status
                                aired: reader.GetString(5),        // Aired
                                demographic: reader.GetString(6),  // Demographic
                                image: reader.GetString(7)         // Image
                            );

                            animes.Add(anime);
                        }
                    }
                }
            }

            return animes;
        }

        public void SaveAnime(Anime anime)
        {
            string query = @"
                INSERT INTO dbo.Animes (Title, Description, Episodes, Status, Aired, Demographic, Image, Archived)
                VALUES (@Title, @Description, @Episodes, @Status, @Aired, @Demographic, @Image, @Archived)";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", anime.Title);
                    command.Parameters.AddWithValue("@Description", anime.Description);
                    command.Parameters.AddWithValue("@Episodes", anime.Episodes);
                    command.Parameters.AddWithValue("@Status", anime.Status);
                    command.Parameters.AddWithValue("@Aired", anime.Aired);
                    command.Parameters.AddWithValue("@Demographic", anime.Demographic);
                    command.Parameters.AddWithValue("@Image", anime.Image);
                    command.Parameters.AddWithValue("@Archived", false);

                    command.ExecuteNonQuery();
                }
            }
        }

        public Anime GetAnimeById(int id)
        {
            Anime anime = null;

            string query = "SELECT * FROM dbo.Animes WHERE ID = @id AND Archived = 0";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            anime = new Anime(
                                id: reader.GetInt32(0),            // ID
                                title: reader.GetString(1),        // Title
                                description: reader.GetString(2),  // Description
                                episodes: reader.GetInt32(3),      // Episodes
                                status: reader.GetString(4),       // Status
                                aired: reader.GetString(5),        // Aired
                                demographic: reader.GetString(6),  // Demographic
                                image: reader.GetString(7)         // Image
                            );
                        }
                    }
                }
            }

            return anime;
        }

        public List<Anime> GetAllAnime()
        {
            List<Anime> animeList = new List<Anime>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
            SELECT ID, Title, Description, Episodes, Status, Aired, Demographic, Image
            FROM dbo.Animes
            WHERE Archived = 0
            ORDER BY ID ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var anime = new Anime(
                                id: reader.GetInt32(0),            // ID
                                title: reader.GetString(1),        // Title
                                description: reader.GetString(2),  // Description
                                episodes: reader.GetInt32(3),      // Episodes
                                status: reader.GetString(4),       // Status
                                aired: reader.GetString(5),        // Aired
                                demographic: reader.GetString(6),  // Demographic
                                image: reader.GetString(7)         // Image
                            );

                            animeList.Add(anime);
                        }
                    }
                }
            }

            return animeList;
        }

        public void ArchiveAnime(int id)
        {
            string query = "UPDATE dbo.Animes SET Archived = 1 WHERE ID = @id";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateAnime(Anime anime)
        {
            string query = @"
                UPDATE dbo.Animes
                SET 
                Title = @Title,
                Description = @Description,
                Episodes = @Episodes,
                Status = @Status,
                Demographic = @Demographic
                WHERE ID = @ID";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", anime.ID);
                    command.Parameters.AddWithValue("@Title", anime.Title);
                    command.Parameters.AddWithValue("@Description", anime.Description);
                    command.Parameters.AddWithValue("@Episodes", anime.Episodes);
                    command.Parameters.AddWithValue("@Status", anime.Status);
                    command.Parameters.AddWithValue("@Demographic", anime.Demographic);

                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
