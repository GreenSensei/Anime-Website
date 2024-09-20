using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer_Entity
{
    public class Anime
    {
        public Anime(int id, string title, string description, int episodes, string status, string aired, string demographic, string image)
        {
            ID = id;
            Title = title;
            Description = description;
            Episodes = episodes;
            Status = status;
            Aired = aired;
            Demographic = demographic;
            Image = image;
        }

        // Private backing fields
        private int _id;
        private string _title;
        private string _description;
        private int _episodes;
        private string _status;
        private string _aired;
        private string _demographic;
        private string _image;

        // Public properties for encapsulation
        public int ID
        {
            get { return _id; }
            private set { _id = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public int Episodes
        {
            get { return _episodes; }
            set { _episodes = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public string Aired
        {
            get { return _aired; }
            set { _aired = value; }
        }

        public string Demographic
        {
            get { return _demographic; }
            set { _demographic = value; }
        }

        public string Image
        {
            get { return _image; }
            set { _image = value; }
        }
    }
}