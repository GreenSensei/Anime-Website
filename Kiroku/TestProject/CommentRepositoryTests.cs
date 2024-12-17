using System;
using System.Collections.Generic;
using System.Linq;
using Logic_Layer_Entity;
using TestProject;

namespace TestProject
{
    [TestClass]
    public class CommentRepositoryTests
    {
        private FakeCommentRepository _commentRepository;
        private FakeUserRepository _userRepository;
        private FakeAnimeRepository _animeRepository;

        [TestInitialize]
        public void Setup()
        {
            _userRepository = new FakeUserRepository();
            _animeRepository = new FakeAnimeRepository();
            _commentRepository = new FakeCommentRepository(_userRepository, _animeRepository);
        }

        [TestMethod]
        public void AddComment_ShouldAddNewComment()
        {
            // Arrange
            var user = _userRepository.GetUserById(1);
            var anime = _animeRepository.GetAnimeById(1);
            var newComment = new Comment(0, user, anime, "Great anime!", DateTime.Now, false);

            // Act
            _commentRepository.AddComment(newComment);

            // Assert
            var allComments = _commentRepository.GetAllComments();
            Assert.IsTrue(allComments.Any(c => c.Comment_Text == "Great anime!"));
        }

        [TestMethod]
        public void GetAllComments_ShouldReturnAllNonArchivedComments()
        {
            // Act
            var comments = _commentRepository.GetAllComments();

            // Assert
            Assert.IsNotNull(comments);
            Assert.IsTrue(comments.All(c => !c.IsArchived));
        }

        [TestMethod]
        public void GetCommentsByAnime_ShouldReturnCommentsForSpecificAnime()
        {
            // Arrange
            int animeId = 1;

            // Act
            var comments = _commentRepository.GetCommentsByAnime(animeId);

            // Assert
            Assert.IsNotNull(comments);
            Assert.IsTrue(comments.All(c => c.Anime.ID == animeId));
        }

        [TestMethod]
        public void DeleteComment_ShouldRemoveCommentFromRepository()
        {
            // Arrange
            var comment = _commentRepository.GetAllComments().FirstOrDefault();

            // Act
            if (comment != null)
            {
                _commentRepository.DeleteComment(comment.ID);
            }

            // Assert
            var deletedComment = _commentRepository.GetCommentById(comment.ID);
            Assert.IsNull(deletedComment);
        }

        [TestMethod]
        public void GetCommentById_ShouldReturnCorrectComment()
        {
            // Arrange
            var existingComment = _commentRepository.GetAllComments().FirstOrDefault();

            // Act
            var retrievedComment = _commentRepository.GetCommentById(existingComment.ID);

            // Assert
            Assert.IsNotNull(retrievedComment);
            Assert.AreEqual(existingComment.ID, retrievedComment.ID);
        }

        [TestMethod]
        public void ArchiveComment_ShouldMarkCommentAsArchived()
        {
            var commentId = 1;

            if (commentId != null)
            {
                _commentRepository.ArchiveComment(commentId);
            }

            var archivedComment = _commentRepository.GetCommentById(commentId);
            Assert.IsNotNull(archivedComment);
            Assert.IsTrue(archivedComment.IsArchived);
        }
    }
}
