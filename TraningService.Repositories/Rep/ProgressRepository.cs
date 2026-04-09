using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;
using Microsoft.EntityFrameworkCore;


namespace TraningService.Repositories.Rep
{
    public class ProgressRepository : IProgressRepository
    {
        private readonly AppDbContext _context;

        public ProgressRepository(AppDbContext context)
        {
            _context = context;
        }

        public Progress GetByUserAndMaterial(int userId, int materialId)
        {
            return _context.Progresses
                .FirstOrDefault(p => p.UserId == userId && p.MaterialId == materialId);
        }

        public List<Progress> GetByCourseAndUser(int userId, int courseId)
        {
            return _context.Progresses
                .Include(p => p.Material)
                .Where(p => p.UserId == userId && p.Material.CourseId == courseId)
                .ToList();
        }

        public void Add(Progress progress)
        {
            _context.Progresses.Add(progress);
            _context.SaveChanges();
        }

        public void Update(Progress progress)
        {
            _context.Progresses.Update(progress);
            _context.SaveChanges();
        }

        public int GetCompletedCount(int userId, int courseId)
        {
            return _context.Progresses
                .Include(p => p.Material)
                .Count(p => p.UserId == userId &&
                           p.Material.CourseId == courseId &&
                           p.IsCompleted);
        }

        public int GetTotalMaterialsCount(int courseId)
        {
            return _context.CourseMaterials
                .Count(m => m.CourseId == courseId);
        }
    }
}
