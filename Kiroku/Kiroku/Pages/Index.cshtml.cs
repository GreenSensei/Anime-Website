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

        public IndexModel(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _animeService = new AnimeService(connectionString);
        }

        public void OnGet()
        {
            AnimeRecommendations = _animeService.GetTopAnimeRecommendations();
        }
    }
}
