using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IUserRepository
    {
        User GetById(int userId);
        User GetByEmail(string email);
        List<User> GetAll();
        List<User> GetActive();
        void Add(User user);
        void Update(User user);
        void Delete(int userId);

        List<Role> GetUserRoles(int userId);
        void AddRole(int userId, int roleId);
        void RemoveRole(int userId, int roleId);

        bool EmailExists(string email);

    }
}
