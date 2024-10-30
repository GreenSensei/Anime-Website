using System.Collections.Generic;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace Logic_Layer_Service
{
    public class AnimeService
    {
        private readonly AnimeRepository _animeRepository;

        public AnimeService(string connectionString)
        {
            _animeRepository = new AnimeRepository(connectionString);
        }

        public List<Anime> GetTopAnimeRecommendations()
        {
            return _animeRepository.GetTopAnimeRecommendations();
        }

        public Task<List<Anime>> SearchAnimesAsync(string searchTerm)
        {
            return _animeRepository.SearchAnimesAsync(searchTerm);
        }

        public Anime GetAnimeById(int id)
        {
            return _animeRepository.GetAnimeById(id);
        }

        public void SaveAnime(Anime anime)
        {
            _animeRepository.SaveAnime(anime);
        }
    }
}
