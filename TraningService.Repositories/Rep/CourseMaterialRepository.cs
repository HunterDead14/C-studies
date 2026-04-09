using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class CourseMaterialRepository : ICourseMaterialRepository
    {
        private readonly AppDbContext _context;

        public CourseMaterialRepository(AppDbContext context)
        {
            _context = context;
        }

        public CourseMaterial GetById(int materialId)
        {
            return _context.CourseMaterials
                .Include(m => m.Course)
                .FirstOrDefault(m => m.MaterialId == materialId);
        }

        public List<CourseMaterial> GetByCourse(int courseId)
        {
            return _context.CourseMaterials
                .Where(m => m.CourseId == courseId)
                .OrderBy(m => m.OrderNumber)
                .ToList();
        }

        public void Add(CourseMaterial material)
        {
            _context.CourseMaterials.Add(material);
            _context.SaveChanges();
        }

        public void Update(CourseMaterial material)
        {
            _context.CourseMaterials.Update(material);
            _context.SaveChanges();
        }

        public void Delete(int materialId)
        {
            var material = GetById(materialId);
            if (material != null)
            {
                _context.CourseMaterials.Remove(material);
                _context.SaveChanges();
            }
        }

        public void UpdateOrder(int materialId, int newOrder)
        {
            var material = GetById(materialId);
            if (material != null)
            {
                material.OrderNumber = newOrder;
                _context.SaveChanges();
            }
        }
    }

}
