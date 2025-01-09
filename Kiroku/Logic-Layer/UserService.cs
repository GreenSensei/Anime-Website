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
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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

        public List<User> SearchUsers(string searchTerm)
        {
            return _userRepository.SearchUsers(searchTerm);
        }

        public void ArchiveUser(int userId)
        {
            _userRepository.ArchiveUser(userId);
        }
    }
}
