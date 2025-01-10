using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public interface IAnimeRepository
    {
        List<Anime> GetTopAnimeRecommendations();
        (List<Anime>, int) SearchAnimes(string searchTerm, int pageNumber = 1, int pageSize = 35);
        Anime GetAnimeById(int id);
        void SaveAnime(Anime anime);
        List<Anime> GetAllAnime();
        void ArchiveAnime(int id);
        void UpdateAnime(Anime anime);
        List<Anime> SearchAnimes(string searchTerm);
    }
}
