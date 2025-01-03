using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public interface IUserRepository
    {
        bool CreateUser(User user);
        User Login(string username, string password);
        User GetUserById(int id);
        List<User> GetAllUsers();
        List<User> SearchUsers(string searchTerm);
        void ArchiveUser(int userId);
    }
}
