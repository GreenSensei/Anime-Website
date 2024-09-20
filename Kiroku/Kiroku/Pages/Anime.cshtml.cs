using Logic_Layer_Entity;
using Logic_Layer_Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kiroku.Pages
{
    public class AnimeModel : PageModel
    {
        private readonly AnimeService _animeService;

        public AnimeModel(AnimeService animeService)
        {
            _animeService = animeService;
        }

        public Anime Anime { get; set; }

        public async Task OnGetAsync(int id)
        {
            Anime = await _animeService.GetAnimeByIdAsync(id);
        }
    }
}
