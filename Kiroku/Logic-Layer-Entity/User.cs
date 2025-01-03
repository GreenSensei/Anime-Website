using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer_Entity
{
    public class User
    {
        public User(int id, string name, string email, string username, string password, bool isArchived)
        {
            ID = id;
            Name = name;
            Email = email;
            Username = username;
            Password = password;
            IsArchived = isArchived;
        }

        public User(int id)
        {
            ID = id;
        }

        public User()
        {

        }

        private int _id;
        private string _name;
        private string _email;
        private string _username;
        private string _password;
        private bool _isArchived;

        public int ID
        {
            get { return _id; }
            private set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public bool IsArchived
        {
            get { return _isArchived; }
            set { _isArchived = value; }
        }
    }
}
