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
        private readonly CommentRepository _commentRepository;

        public CommentService(CommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public List<Comment> GetCommentsByAnime(int animeId)
        {
            return _commentRepository.GetCommentsByAnime(animeId);
        }

        public void AddComment(Comment comment)
        {
            _commentRepository.AddComment(comment);
        }
    }
}
