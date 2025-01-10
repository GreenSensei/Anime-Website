using Logic_Layer;
using Logic_Layer.Strategies;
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

                    _recommendationService.GetStrategy("personalized");
                    AnimeRecommendations = _recommendationService.GetRecommendationsForUser(userId) ?? new List<Anime>();

                    if (!AnimeRecommendations.Any())
                    {
                        _recommendationService.GetStrategy("popularity");
                        AnimeRecommendations = _recommendationService.GetRecommendationsForUser(0) ?? new List<Anime>();
                    }
                }
            }
            else
            {
                _recommendationService.GetStrategy("popularity");
                TopReviewedAnimes = _recommendationService.GetRecommendationsForUser(0) ?? new List<Anime>();
            }
        }
    }
}