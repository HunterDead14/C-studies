using System;
using System.Collections.Generic;
using System.Text;
using TrainigService.Servies.Helper;
using TrainigService.Servies.Interface;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TrainigService.Servies.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IOperationLogRepository _logRepo;

        public AuthService(IUserRepository userRepo, IOperationLogRepository logRepo)
        {
            _userRepo = userRepo;
            _logRepo = logRepo;
        }

        public User Login(string email, string password)
        {
            var user = _userRepo.GetByEmail(email);

            if (user == null)
            {
                return null;
            }

            if (!user.IsActive)
            {
                return null;
            }

            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                return null;
            }

            LogOperation(user.UserId, "Login", $"Користувач {user.FullName} увійшов у систему");

            return user;
        }

    
        public void Logout(int userId)
        {
            var user = _userRepo.GetById(userId);
            if (user != null)
            {
                LogOperation(userId, "Logout", $"Користувач {user.FullName} вийшов з системи");
            }
        }


        public List<Role> GetUserRoles(int userId)
        {
            return _userRepo.GetUserRoles(userId);
        }


        public bool HasRole(int userId, string roleName)
        {
            var roles = GetUserRoles(userId);
            return roles.Any(r => r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase));
        }


        public bool IsAdmin(int userId)
        {
            return HasRole(userId, "Адміністратор");
        }



        public bool IsTrainer(int userId)
        {
            return HasRole(userId, "Тренер");
        }

        public bool IsEmployee(int userId)
        {
            return HasRole(userId, "Співробітник");
        }


        private void LogOperation(int userId, string operationType, string description)
        {
            var log = new OperationLog
            {
                UserId = userId,
                OperationType = operationType,
                Description = description,
                Timestamp = DateTime.Now
            };

            _logRepo.Add(log);
        }
    }
}
