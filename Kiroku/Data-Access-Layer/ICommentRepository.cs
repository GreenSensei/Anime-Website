using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public interface ICommentRepository
    {
        List<Comment> GetAllComments();
        void AddComment(Comment comment);
        List<Comment> GetCommentsByAnime(int animeId);
        void DeleteComment(int commentId);
        Comment GetCommentById(int commentId);
        void ArchiveComment(int commentId);
        int GetCommentCountByUserId(int userId);
    }
}
