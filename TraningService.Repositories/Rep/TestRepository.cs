using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace TraningService.Repositories.Rep
{
    public class TestRepository : ITestRepository
    {
        private readonly AppDbContext _context;

        public TestRepository(AppDbContext context)
        {
            _context = context;
        }

        public Tests GetById(int testId)
        {
            return _context.Tests
                .Include(t => t.Course)
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefault(t => t.TestId == testId);
        }

        public List<Tests> GetByCourse(int courseId)
        {
            return _context.Tests
                .Include(t => t.Questions)
                .Where(t => t.CourseId == courseId)
                .ToList();
        }

        public void Add(Tests test)
        {
            _context.Tests.Add(test);
            _context.SaveChanges();
        }

        public void Update(Tests test)
        {
            _context.Tests.Update(test);
            _context.SaveChanges();
        }

        public void Delete(int testId)
        {
            var test = GetById(testId);
            if (test != null)
            {
                _context.Tests.Remove(test);
                _context.SaveChanges();
            }
        }
    }
}
