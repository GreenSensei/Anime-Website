using System.Collections.Generic;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace Logic_Layer_Service
{
    public class AnimeService
    {
        private readonly AnimeRepository _animeRepository;

        // Initialize the service with the repository
        public AnimeService(string connectionString)
        {
            _animeRepository = new AnimeRepository(connectionString);
        }

        // Method to get the top 10 anime recommendations
        public List<Anime> GetTopAnimeRecommendations()
        {
            return _animeRepository.GetTopAnimeRecommendations();
        }

        public Task<List<Anime>> SearchAnimesAsync(string searchTerm)
        {
            return _animeRepository.SearchAnimesAsync(searchTerm);
        }
    }
}
