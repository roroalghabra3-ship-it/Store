using Model;
using System.Collections.Generic;

namespace BusinessLogic.Interfaces
{
    public interface IUserService
    {
        bool Register(User user);
        User? Login(Login login);
        void InitializeAdmin();
        IEnumerable<User> GetAllUsers();
        IEnumerable<User> SearchUsers(string query);
    }
}
