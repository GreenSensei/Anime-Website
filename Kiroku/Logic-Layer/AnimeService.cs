using System.Collections.Generic;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace Logic_Layer_Service
{
    public class AnimeService
    {
        private readonly IAnimeRepository _animeRepository;

        public AnimeService(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository;
        }

        public List<Anime> GetTopAnimeRecommendations()
        {
            return _animeRepository.GetTopAnimeRecommendations();
        }

        public (List<Anime>, int) Search(string keyword, int pageNumber = 1, int pageSize = 35)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return (new List<Anime>(), 0);

            return _animeRepository.SearchAnimes(keyword, pageNumber, pageSize);
        }

        public Anime GetAnimeById(int id)
        {
            return _animeRepository.GetAnimeById(id);
        }

        public void SaveAnime(Anime anime)
        {
            _animeRepository.SaveAnime(anime);
        }

        public void ArchiveAnime(int animeId)
        {
            _animeRepository.ArchiveAnime(animeId);
        }

        public List<Anime> GetAllAnime()
        {
            return _animeRepository.GetAllAnime();
        }

        public void UpdateAnime(Anime anime)
        {
            _animeRepository.UpdateAnime(anime);
        }

        public List<Anime> SearchAnimes(string searchTerm)
        {
            return _animeRepository.SearchAnimes(searchTerm);
        }
    }
}
