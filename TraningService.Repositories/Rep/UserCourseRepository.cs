using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;
using Microsoft.EntityFrameworkCore;


namespace TraningService.Repositories.Rep
{
    public class UserCourseRepository : IUserCourseRepository
    {
        private readonly AppDbContext _context;

        public UserCourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public UserCourse GetByCourseAndUser(int userId, int courseId)
        {
            return _context.UserCourses
                .Include(uc => uc.Course)
                .Include(uc => uc.User)
                .FirstOrDefault(uc => uc.UserId == userId && uc.CourseId == courseId);
        }

        public List<UserCourse> GetByUser(int userId)
        {
            return _context.UserCourses
                .Include(uc => uc.Course)
                    .ThenInclude(c => c.Trainer)
                .Where(uc => uc.UserId == userId)
                .ToList();
        }

        public void Add(UserCourse userCourse)
        {
            _context.UserCourses.Add(userCourse);
            _context.SaveChanges();
        }

        public void Update(UserCourse userCourse)
        {
            _context.UserCourses.Update(userCourse);
            _context.SaveChanges();
        }

        public bool IsEnrolled(int userId, int courseId)
        {
            return _context.UserCourses.Any(uc => uc.UserId == userId && uc.CourseId == courseId);
        }
    }
}
