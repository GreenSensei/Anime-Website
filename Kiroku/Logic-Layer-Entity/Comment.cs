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
        public Comment(int id, User user, Anime anime, string comment_text, DateTime created_at, bool isarchived)
        {
            ID = id;
            User = user;
            Anime = anime;
            Comment_Text = comment_text;
            Created_At = created_at;
            IsArchived = isarchived;
        }

        private int _id;
        private User _user;
        private Anime _anime;
        private string _comment_text;
        private DateTime _created_at;
        private bool _isarchived;

        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public User User
        {
            get { return _user; }
            set { _user = value; }
        }

        public Anime Anime
        {
            get { return _anime; }
            set { _anime = value;}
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

        public bool IsArchived
        {
            get { return _isarchived; }
            set { _isarchived = value;}
        }
    }
}
