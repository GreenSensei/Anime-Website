using Logic_Layer_Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Logic_Layer_Entity;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Kiroku.Pages
{
    public class SearchModel : PageModel
    {
        private readonly AnimeService _animeService;

        public List<Anime> SearchResults { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 35;
        public int TotalPages { get; set; }
        public string CurrentSearchTerm { get; set; }

        public SearchModel(AnimeService animeService)
        {
            _animeService = animeService;
        }

        public void OnGet(string keyword, int? pageNumber)
        {
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                CurrentSearchTerm = keyword;
                CurrentPage = pageNumber ?? 1;

                var (results, totalCount) = _animeService.Search(keyword, CurrentPage, PageSize);
                SearchResults = results;
                TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            }
            else
            {
                SearchResults = new List<Anime>();
                TotalPages = 0;
            }
        }
    }
}