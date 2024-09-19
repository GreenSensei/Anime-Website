using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer_Entity
{
    public class User
    {
        public User(int id, string name, string email, string username, string password)
        {
            ID = id;
            Name = name;
            Email = email;
            Username = username;
            Password = password;
        }

        protected int ID;
        protected string Name;
        protected string Email;
        protected string Username;
        protected string Password;
    }
}
