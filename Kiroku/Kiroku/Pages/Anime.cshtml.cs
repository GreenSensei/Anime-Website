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

        public AnimeModel(AnimeService animeService, CommentService commentService)
        {
            _animeService = animeService;
            _commentService = commentService;
        }

        public Anime Anime { get; set; }
        public List<Comment> Comments { get; set; }

        public void OnGet(int id)
        {
            Anime = _animeService.GetAnimeById(id);
            Comments = _commentService.GetCommentsByAnime(id);
        }
    }
}