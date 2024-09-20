using Logic_Layer_Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Logic_Layer_Entity;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kiroku.Pages
{
    public class SearchModel : PageModel
    {
        private readonly AnimeService _animeService;

        public SearchModel(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _animeService = new AnimeService(connectionString);
        }

        public List<Anime> SearchResults { get; set; }

        public async Task OnGetAsync(string keyword)
        {
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                SearchResults = await _animeService.SearchAnimesAsync(keyword);
            }
            else
            {
                SearchResults = new List<Anime>();
            }
        }
    }
}
