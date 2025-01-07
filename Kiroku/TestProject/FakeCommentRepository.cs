using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{
    public class FakeCommentRepository : ICommentRepository
    {
        private readonly List<Comment> _comments;
        private readonly IUserRepository _userRepository;
        private readonly IAnimeRepository _animeRepository;

        public FakeCommentRepository(IUserRepository userRepository, IAnimeRepository animeRepository)
        {
            _userRepository = userRepository;
            _animeRepository = animeRepository;

            _comments = new List<Comment>
            {
                new Comment(1, _userRepository.GetUserById(1), _animeRepository.GetAnimeById(1), "Great anime!", DateTime.Now.AddDays(-5), false),
                new Comment(2, _userRepository.GetUserById(2), _animeRepository.GetAnimeById(2), "Loved the characters!", DateTime.Now.AddDays(-2), false),
                new Comment(3, _userRepository.GetUserById(1), _animeRepository.GetAnimeById(3), "Amazing story!", DateTime.Now.AddDays(-10), false),
                new Comment(4, _userRepository.GetUserById(3), _animeRepository.GetAnimeById(2), "A bit slow at times.", DateTime.Now.AddDays(-1), false),
                new Comment(5, _userRepository.GetUserById(4), _animeRepository.GetAnimeById(4), "Fantastic visuals!", DateTime.Now.AddDays(-7), false)
            };
        }

        public List<Comment> GetAllComments()
        {
            return _comments.Where(c => !c.IsArchived).ToList();
        }

        public void AddComment(Comment comment)
        {
            int newId = _comments.Any() ? _comments.Max(c => c.ID) + 1 : 1;
            var newComment = new Comment(newId, comment.User, comment.Anime, comment.Comment_Text, comment.Created_At, comment.IsArchived);
            _comments.Add(newComment);
        }

        public List<Comment> GetCommentsByAnime(int animeId)
        {
            return _comments.Where(c => c.Anime.ID == animeId && !c.IsArchived).ToList();
        }

        public void DeleteComment(int commentId)
        {
            var comment = _comments.FirstOrDefault(c => c.ID == commentId);
            if (comment != null)
            {
                _comments.Remove(comment);
            }
        }

        public Comment GetCommentById(int commentId)
        {
            return _comments.FirstOrDefault(c => c.ID == commentId);
        }

        public void ArchiveComment(int commentId)
        {
            var comment = _comments.FirstOrDefault(c => c.ID == commentId);

            if (comment != null)
            {
                comment.IsArchived = true;
            }
            else
            {
                throw new Exception("No comment found with the provided ID.");
            }
        }

        public int GetCommentCountByUserId(int userId)
        {
            throw new NotImplementedException();
        }
    }
}
