using Data_Access_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        public UserService(string connectionString)
        {
            _userRepository = new UserRepository(connectionString);
        }

        public bool CreateUser(User user)
        {
            return _userRepository.CreateUser(user);
        }

        public User Login(string username, string password)
        {
            User user = _userRepository.Login(username, password);
            if (user != null)
            {
                return user;
            }
            else
            {
                throw new Exception("No User Found");
            }
        }

        public User GetUserById(int id)
        {
            User user = _userRepository.GetUserById(id);
            if (user != null)
            {
                return user;
            }
            else
            {
                return null;
            }
        }
    }
}
