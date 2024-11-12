using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Logic_Layer_Entity;
using Logic_Layer_Service;
using Microsoft.Extensions.Configuration;

namespace Kiroku.Pages
{
    public class IndexModel : PageModel
    {
        public List<Anime> AnimeRecommendations { get; set; }

        private readonly AnimeService _animeService;

        public IndexModel(AnimeService animeService)
        {
            _animeService = animeService;
        }

        public void OnGet()
        { 
            AnimeRecommendations = _animeService.GetTopAnimeRecommendations();
        }
    }
}
