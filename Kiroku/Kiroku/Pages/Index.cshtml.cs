using Logic_Layer;
using Logic_Layer_Entity;
using Logic_Layer_Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Kiroku.Pages
{
    public class IndexModel : PageModel
    {
        public List<Anime> AnimeRecommendations { get; set; } = new List<Anime>();
        public List<Anime> TopReviewedAnimes { get; set; } = new List<Anime>();

        private readonly RecommendationService _recommendationService;
        private readonly AnimeService _animeService;

        public IndexModel(RecommendationService recommendationService, AnimeService animeService)
        {
            _recommendationService = recommendationService;
            _animeService = animeService;
        }

        public void OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim != null)
                {
                    int userId = int.Parse(userIdClaim.Value);
                    AnimeRecommendations = _recommendationService.GetRecommendationsForUser(userId) ?? new List<Anime>();
                }
            }
            else
            {
                TopReviewedAnimes = _animeService.GetTopAnimeRecommendations() ?? new List<Anime>();
            }
        }
    }
}
