using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IUserRepository
    {
        User GetById(int userId);

        User GetByUsername(string username);

        List<User> GetAll();

        int Add(User user);

        bool Update(User user);

        bool UpdateLastLogin(int userId);

        List<User> GetActiveApprovers();
    }
}
