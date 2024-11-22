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
        Task<List<Anime>> SearchAnimesAsync(string searchTerm);
        Anime GetAnimeById(int id);
        void SaveAnime(Anime anime);
        List<Anime> GetAllAnime();
        void ArchiveAnime(int id);
        void UpdateAnime(Anime anime);
    }
}
