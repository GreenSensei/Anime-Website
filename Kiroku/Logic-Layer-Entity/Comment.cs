using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

        private int _id;
        private int _user_id;
        private int _anime_id;
        private string _comment_text;
        private DateTime _created_at;

        public int ID
        {
            get { return _id; }
            private set { _id = value; }
        }

        public int User_ID
        {
            get { return _user_id; }
            private set { _user_id = value;}
        }

        public int Anime_ID
        {
            get { return _anime_id; }
            private set { _anime_id = value;}
        }

        public string Comment_Text
        {
            get { return _comment_text; }
            set { _comment_text = value;}
        }

        public DateTime Created_At
        {
            get { return _created_at; }
            set { _created_at = value;}
        }
    }
}
