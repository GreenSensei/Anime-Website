using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace TestProject
{
    public class FakeAnimeRepository : IAnimeRepository
    {
        private readonly List<Anime> _animes;

        public FakeAnimeRepository()
        {
            _animes = new List<Anime>
            {
                new Anime(1, "Naruto", "Ninja adventures", 220, "Completed", "2002-2007", "Shonen", "image1.jpg"),
                new Anime(2, "One Piece", "Pirate adventures", 1000, "Ongoing", "1999-", "Shonen", "image2.jpg"),
                new Anime(3, "Attack on Titan", "Humans vs Titans", 75, "Completed", "2013-2023", "Shonen", "image3.jpg"),
                new Anime(4, "Demon Slayer", "Demon hunting", 26, "Ongoing", "2019-", "Shonen", "image4.jpg"),
                new Anime(5, "My Hero Academia", "Superhero school", 113, "Ongoing", "2016-", "Shonen", "image5.jpg"),
                new Anime(6, "Death Note", "Mind games with a death god", 37, "Completed", "2006-2007", "Thriller", "image6.jpg"),
                new Anime(7, "Fullmetal Alchemist: Brotherhood", "Alchemy and brotherhood", 64, "Completed", "2009-2010", "Adventure", "image7.jpg"),
                new Anime(8, "Hunter x Hunter", "Hunter exams and beyond", 148, "Hiatus", "2011-2014", "Shonen", "image8.jpg"),
                new Anime(9, "Tokyo Ghoul", "Ghouls in Tokyo", 24, "Completed", "2014-2015", "Horror", "image9.jpg"),
                new Anime(10, "Sword Art Online", "Trapped in a game world", 97, "Ongoing", "2012-", "Fantasy", "image10.jpg"),
                new Anime(11, "Bleach", "Shinigami adventures", 366, "Completed", "2004-2012", "Shonen", "image11.jpg"),
                new Anime(12, "Steins;Gate", "Time travel thriller", 24, "Completed", "2011", "Sci-Fi", "image12.jpg"),
                new Anime(13, "Code Geass", "Mecha rebellion", 50, "Completed", "2006-2008", "Mecha", "image13.jpg"),
                new Anime(14, "Dragon Ball Z", "Superpowered martial arts", 291, "Completed", "1989-1996", "Shonen", "image14.jpg"),
                new Anime(15, "Black Clover", "Magic and rivalry", 170, "Ongoing", "2017-", "Shonen", "image15.jpg"),
                new Anime(16, "Re:Zero", "Time-loop fantasy", 50, "Ongoing", "2016-", "Fantasy", "image16.jpg"),
                new Anime(17, "Fairy Tail", "Magical guild adventures", 328, "Completed", "2009-2019", "Shonen", "image17.jpg"),
                new Anime(18, "Jujutsu Kaisen", "Cursed energy battles", 24, "Ongoing", "2020-", "Shonen", "image18.jpg"),
                new Anime(19, "Haikyuu!!", "High school volleyball", 85, "Completed", "2014-2020", "Sports", "image19.jpg"),
                new Anime(20, "Cowboy Bebop", "Space bounty hunting", 26, "Completed", "1998-1999", "Sci-Fi", "image20.jpg"),
                new Anime(21, "Neon Genesis Evangelion", "Psychological mecha", 26, "Completed", "1995-1996", "Mecha", "image21.jpg"),
                new Anime(22, "Monster", "Thriller mystery", 74, "Completed", "2004-2005", "Thriller", "image22.jpg"),
                new Anime(23, "Vinland Saga", "Viking epic", 24, "Ongoing", "2019-", "Historical", "image23.jpg"),
                new Anime(24, "Erased", "Time travel mystery", 12, "Completed", "2016", "Thriller", "image24.jpg"),
                new Anime(25, "Clannad", "Heartwarming school life", 49, "Completed", "2007-2009", "Slice of Life", "image25.jpg"),
            };
        }

        public List<Anime> GetTopAnimeRecommendations()
        {
            return _animes.Take(10).ToList();
        }

        public async Task<List<Anime>> SearchAnimesAsync(string searchTerm)
        {
            return await Task.FromResult(
                _animes.Where(a => a.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList());
        }

        public void SaveAnime(Anime anime)
        {
            _animes.Add(anime);
        }

        public Anime GetAnimeById(int id)
        {
            return _animes.FirstOrDefault(a => a.ID == id);
        }

        public List<Anime> GetAllAnime()
        {
            return new List<Anime>(_animes);
        }

        public void ArchiveAnime(int id)
        {
            var anime = _animes.FirstOrDefault(a => a.ID == id);
            if (anime != null)
            {
                _animes.Remove(anime);
            }
        }

        public void UpdateAnime(Anime anime)
        {
            var existingAnime = _animes.FirstOrDefault(a => a.ID == anime.ID);
            if (existingAnime != null)
            {
                existingAnime.Title = anime.Title;
                existingAnime.Description = anime.Description;
                existingAnime.Episodes = anime.Episodes;
                existingAnime.Status = anime.Status;
                existingAnime.Aired = anime.Aired;
                existingAnime.Demographic = anime.Demographic;
            }
        }

        public (List<Anime>, int) SearchAnimes(string searchTerm, int pageNumber = 1, int pageSize = 35)
        {
            // Filter the list based on the search term
            var filteredAnimes = new List<Anime>();
            foreach (var anime in _animes)
            {
                if (anime.Title.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    filteredAnimes.Add(anime);
                }
            }

            // Calculate total count
            var totalCount = filteredAnimes.Count;

            // Apply pagination
            var paginatedAnimes = new List<Anime>();
            int startIndex = (pageNumber - 1) * pageSize;
            int endIndex = startIndex + pageSize;

            for (int i = startIndex; i < endIndex && i < totalCount; i++)
            {
                paginatedAnimes.Add(filteredAnimes[i]);
            }

            return (paginatedAnimes, totalCount);
        }

        public List<Anime> SearchAnimes(string searchTerm)
        {
            throw new NotImplementedException();
        }
    }
}
