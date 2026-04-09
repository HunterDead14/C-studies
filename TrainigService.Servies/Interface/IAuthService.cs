using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TrainigService.Servies.Interface
{
         public interface IAuthService
    {
        User Login(string email, string password);
        void Logout (int userId);

        List<Role> GetUserRoles(int userId);
        bool HasRole(int userId, string roleName);

        bool IsAdmin(int userId);

        bool IsTrainer(int userId);
        bool IsEmployee(int userId);







    }
}
