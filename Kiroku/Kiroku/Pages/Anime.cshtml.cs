using Data_Access_Layer;
using Logic_Layer;
using Logic_Layer_Entity;
using Logic_Layer_Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace Kiroku.Pages
{
    public class AnimeModel : PageModel
    {
        private readonly AnimeService _animeService;
        private readonly CommentService _commentService;
        private readonly RatingService _ratingService;
        private readonly UserService _userService;

        public AnimeModel(AnimeService animeService, CommentService commentService, RatingService ratingService, UserService userService)
        {
            _animeService = animeService;
            _commentService = commentService;
            _ratingService = ratingService;
            _userService = userService;
        }

        public Anime Anime { get; set; }
        public List<Comment> Comments { get; set; }
        public double AverageRating { get; set; }
        public Rating UserRating { get; set; }

        public IActionResult OnGet(int id)
        {
            Anime = _animeService.GetAnimeById(id);

            if (Anime == null)
            {
                return Redirect("/Index");
            }

            Comments = _commentService.GetCommentsByAnime(id) ?? new List<Comment>();
            AverageRating = _ratingService.GetAverageRating(id);

            if (User.Identity.IsAuthenticated)
            {
                int userId = GetUserIdFromClaims(User);

                if (userId > 0)
                {
                    UserRating = _ratingService.GetUserRating(userId, id);
                }
            }

            return Page();
        }

        public IActionResult OnPostAddComment(int animeId, string content)
        {
            if (User.Identity.IsAuthenticated)
            {
                if(!content.IsNullOrEmpty())
                {
                    int userId = GetUserIdFromClaims(User);
                    var user = new User(userId);
                    var anime = new Anime(animeId);
                    var comment = new Comment(0, user, anime, content, DateTime.Now, false);

                    _commentService.AddComment(comment);
                }
            }

            return RedirectToPage(new { id = animeId });
        }

        public IActionResult OnPostSubmitRating(int animeId, int rate)
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userId, out int userIdInt))
                {
                    var rating = new Rating(new User(userIdInt), new Anime(animeId), rate, DateTime.Now);
                    _ratingService.AddOrUpdateRating(rating);
                }
                else
                {
                    //idk yet maybe error
                }
            }

            return RedirectToPage(new { id = animeId });
        }

        private int GetUserIdFromClaims(ClaimsPrincipal user)
        {
            var userIdClaim = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }

            return -1;
        }
    }
}
