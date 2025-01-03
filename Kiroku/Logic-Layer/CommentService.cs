using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public class CommentService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public List<Comment> GetAllComments()
        {
            return _commentRepository.GetAllComments();
        }

        public int GetCommentCountByUserId(int userId)
        {
            return _commentRepository.GetCommentCountByUserId(userId);
        }

        public List<Comment> GetCommentsByAnime(int animeId)
        {
            return _commentRepository.GetCommentsByAnime(animeId);
        }

        public void AddComment(Comment comment)
        {
            _commentRepository.AddComment(comment);
        }

        public void ArchiveComment(int commentId)
        {
            try
            {
                _commentRepository.ArchiveComment(commentId);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while archiving the comment.", ex);
            }
        }
    }
}
