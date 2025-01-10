using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data_Access_Layer;
using Logic_Layer_Entity;

namespace TestProject
{
    [TestClass]
    public class AnimeRepositoryTests
    {
        private IAnimeRepository animeRepository;

        [TestInitialize]
        public void Setup()
        {
            animeRepository = new FakeAnimeRepository();
        }

        [TestMethod]
        public void GetTopAnimeRecommendations_ShouldReturnTop10Animes()
        {
            var topAnimes = animeRepository.GetTopAnimeRecommendations();

            Assert.AreEqual(10, topAnimes.Count);
            CollectionAssert.AllItemsAreNotNull(topAnimes);
        }

        [TestMethod]
        [DataRow("Naruto", 1, 5)]
        [DataRow("One Piece", 1, 5)]
        public void SearchAnimes_ValidTerm_ShouldReturnMatchingAnimes(string searchTerm, int pageNumber, int pageSize)
        {
            var fakeRepository = new FakeAnimeRepository();

            var (result, totalCount) = fakeRepository.SearchAnimes(searchTerm, pageNumber, pageSize);

            Assert.IsNotNull(result, "The result list should not be null.");
            Assert.IsTrue(totalCount > 0, "Total count should be greater than zero.");
            Assert.IsTrue(result.Count > 0, "The result list should contain at least one matching anime.");
            foreach (var anime in result)
            {
                Assert.IsTrue(
                    anime.Title.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0,
                    $"Anime '{anime.Title}' should match the search term '{searchTerm}'."
                );
            }
            Assert.IsTrue(result.Count <= pageSize, "The result count should not exceed the specified page size.");
        }

        [TestMethod]
        public void SaveAnime_ValidAnime_ShouldSaveSuccessfully()
        {
            var anime = new Anime(26, "New Anime", "Description", 12, "Ongoing", "2024", "Shonen", "image_url");

            animeRepository.SaveAnime(anime);
            var retrievedAnime = animeRepository.GetAnimeById(26);

            Assert.IsNotNull(retrievedAnime);
            Assert.AreEqual(anime.Title, retrievedAnime.Title);
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        public void GetAnimeById_ValidId_ShouldReturnAnime(int animeId)
        {
            var anime = animeRepository.GetAnimeById(animeId);

            Assert.IsNotNull(anime);
            Assert.AreEqual(animeId, anime.ID);
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(0)]
        public void GetAnimeById_InvalidId_ShouldReturnNull(int animeId)
        {
            var anime = animeRepository.GetAnimeById(animeId);

            Assert.IsNull(anime);
        }

        [TestMethod]
        public void GetAllAnime_ShouldReturnAllAnimes()
        {
            var allAnimes = animeRepository.GetAllAnime();

            Assert.IsTrue(allAnimes.Count > 0);
            CollectionAssert.AllItemsAreNotNull(allAnimes);
        }

        [TestMethod]
        public void ArchiveAnime_ValidId_ShouldArchiveAnime()
        {
            int animeId = 1;

            animeRepository.ArchiveAnime(animeId);
            var archivedAnime = animeRepository.GetAnimeById(animeId);

            Assert.IsNull(archivedAnime);
        }

        [TestMethod]
        public void UpdateAnime_ValidAnime_ShouldUpdateSuccessfully()
        {
            var anime = animeRepository.GetAnimeById(1);
            anime.Title = "Updated Title";

            animeRepository.UpdateAnime(anime);
            var updatedAnime = animeRepository.GetAnimeById(1);

            Assert.AreEqual("Updated Title", updatedAnime.Title);
        }
    }
}
