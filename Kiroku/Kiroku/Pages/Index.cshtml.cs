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
                    // Set the personalized strategy
                    _recommendationService.GetStrategy("personalized");
                    // Get personalized recommendations for the user
                    AnimeRecommendations = _recommendationService.GetRecommendationsForUser(userId) ?? new List<Anime>();

                    // If no personalized recommendations are available, fall back to popularity-based
                    if (!AnimeRecommendations.Any())
                    {
                        // Switch to popularity-based strategy
                        _recommendationService.GetStrategy("popularity");
                        // Get top anime based on popularity
                        AnimeRecommendations = _recommendationService.GetRecommendationsForUser(0) ?? new List<Anime>();
                    }
                }
            }
            else
            {
                // Set the popularity-based strategy
                _recommendationService.GetStrategy("popularity");

                // Get top anime based on popularity
                TopReviewedAnimes = _recommendationService.GetRecommendationsForUser(0) ?? new List<Anime>();
            }
        }
    }
}