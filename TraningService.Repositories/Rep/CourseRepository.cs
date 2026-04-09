using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public Course GetById(int courseId)
        {
            return _context.Courses
                .Include(c => c.Program)
                .Include(c => c.Trainer)
                .Include(c => c.Creator)
                .Include(c => c.CourseMaterials)
                .FirstOrDefault(c => c.CourseId == courseId);
        }

        public List<Course> GetAll()
        {
            return _context.Courses
                .Include(c => c.Program)
                .Include(c => c.Trainer)
                .Include(c => c.Creator)
                .ToList();
        }

        public List<Course> GetByStatus(string status)
        {
            return _context.Courses
                .Include(c => c.Program)
                .Include(c => c.Trainer)
                .Where(c => c.Status == status)
                .ToList();
        }

        public List<Course> GetByTrainer(int trainerId)
        {
            return _context.Courses
                .Include(c => c.Program)
                .Include(c => c.Trainer)
                .Where(c => c.TrainerId == trainerId)
                .ToList();
        }

        public List<Course> GetByProgram(int programId)
        {
            return _context.Courses
                .Include(c => c.Trainer)
                .Where(c => c.ProgramId == programId)
                .ToList();
        }

        public void Add(Course course)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();
        }

        public void Update(Course course)
        {
            _context.Courses.Update(course);
            _context.SaveChanges();
        }

        public void Delete(int courseId)
        {
            var course = GetById(courseId);
            if (course != null)
            {
                course.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}
