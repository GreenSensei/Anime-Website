using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer_Entity
{
    public class Comment
    {
        public Comment(int id, int user_id, int anime_id, string comment_text, DateTime created_at)
        {
            ID = id;
            User_ID = user_id;
            Anime_ID = anime_id;
            Comment_Text = comment_text;
            Created_At = created_at;
        }

        protected int ID;
        protected int User_ID;
        protected int Anime_ID;
        protected string Comment_Text;
        protected DateTime Created_At;

    }
}
