using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer_Entity
{
    public class Anime
    {
        public Anime(int id, string title, string description, int episodes, string status, string aired, string demographic, Image image)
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

        protected int ID;
        protected string Title;
        protected string Description;
        protected int Episodes;
        protected string Status;
        protected string Aired;
        protected string Demographic;
        protected Image Image;
    }
}
