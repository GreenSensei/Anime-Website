using Data_Access_Layer;
using Logic_Layer;
using Logic_Layer_Entity;
using Logic_Layer_Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kiroku.Pages
{
    public class AnimeModel : PageModel
    {
        private readonly AnimeService _animeService;
        private readonly CommentService _commentService;
        private readonly RatingService _ratingService;

        public AnimeModel(AnimeService animeService, CommentService commentService, RatingService ratingService)
        {
            _animeService = animeService;
            _commentService = commentService;
            _ratingService = ratingService;
        }

        public Anime Anime { get; set; }
        public List<Comment> Comments { get; set; }
        public decimal AverageRating { get; set; }
        public Rating UserRating { get; set; }

        public IActionResult OnGet(int id)
        {
            Anime = _animeService.GetAnimeById(id);
            if (Anime == null)
            {
                return Redirect("/Index");  
            }
            
            Comments = _commentService.GetCommentsByAnime(id);
            AverageRating = _ratingService.GetAverageRating(id);

            if (User.Identity.IsAuthenticated)
            {
                int userId = 1;
                UserRating = _ratingService.GetUserRating(userId, id);
            }

            return Page();
        }

        public IActionResult OnPostSubmitRating(int animeId, int rate)
        {
            if (User.Identity.IsAuthenticated)
            {
                int userId = 1;
                var rating = new Rating(new User(userId), new Anime(animeId), rate, DateTime.Now);
                _ratingService.AddOrUpdateRating(rating);
            }

            return RedirectToPage(new { id = animeId });
        }
    }
}