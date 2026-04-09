using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User GetById(int userId)
        {
            return _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Roles)
                .FirstOrDefault(u => u.UserId == userId);
        }
        public User GetByEmail(string email)
        {
            return _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Roles)
                .FirstOrDefault(u => u.Email == email);
        }

        public List<User> GetAll()
        {
            return _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Roles)
                .ToList();
        }


        public List<User> GetActive()
        {
            return _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Roles)
                .Where(u => u.IsActive)
                .ToList();
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }



        public void Update(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }


        public void Delete(int userId)
        {
            var user = GetById(userId);
            if (user != null)
            {
                user.IsActive = false;
                _context.SaveChanges();
            }
        }


        public List<Role> GetUserRoles(int userId)
        {
            return _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Roles)
                .Select(ur => ur.Roles)
                .ToList();
        }

        public void AddRole(int userId, int roleId)
        {
            // Перевірити чи вже не має цієї ролі
            var exists = _context.UserRoles.Any(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (!exists)
            {
                _context.UserRoles.Add(new UserRole
                {
                    UserId = userId,
                    RoleId = roleId
                });
                _context.SaveChanges();
            }
        }


        public void RemoveRole(int userId, int roleId)
        {
            var userRole = _context.UserRoles
                .FirstOrDefault(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (userRole != null)
            {
                _context.UserRoles.Remove(userRole);
                _context.SaveChanges();
            }
        }


        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }

    }
}
