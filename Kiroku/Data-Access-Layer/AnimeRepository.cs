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
    public class AnimeRepository
    {
        private readonly string _connectionString;

        public AnimeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Method to fetch the first 10 anime recommendations from the database
        public List<Anime> GetTopAnimeRecommendations()
        {
            // Create a list to store the anime records
            List<Anime> animeList = new List<Anime>();

            // Create SQL connection using the provided connection string
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                // Open the connection
                connection.Open();

                // Define the SQL query to fetch the top 10 anime records
                string query = @"
                    SELECT TOP 10 ID, Title, Description, Episodes, Status, Aired, Demographic, Image
                    FROM dbo.Animes
                    ORDER BY ID ASC";

                // Use SqlCommand to execute the query
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Execute the query and get the results using SqlDataReader
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Create a new Anime object for each row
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

                            // Add the Anime object to the list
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

            var query = "SELECT * FROM dbo.animes WHERE Title LIKE @searchTerm";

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
    }
}
