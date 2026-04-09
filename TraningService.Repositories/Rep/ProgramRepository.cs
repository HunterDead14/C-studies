using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class ProgramRepository : IProgramRepository
    {
        private readonly AppDbContext _context;

        public ProgramRepository(AppDbContext context)
        {   
            _context = context;
        }

        public Program GetById(int programId)
        {
            return _context.Programs
                .Include(p => p.Creator)
                .Include(p => p.Courses)
                .FirstOrDefault(p => p.ProgramId == programId);
        }

        public List<Program> GetAll()
        {
            return _context.Programs
                .Include(p => p.Creator)
                .Include(p => p.Courses)
                .ToList();
        }

        public List<Program> GetActive()
        {
            return _context.Programs
                .Include(p => p.Creator)
                .Include(p => p.Courses)
                .Where(p => p.IsActive)
                .ToList();
        }

        public void Add(Program program)
        {
            _context.Programs.Add(program);
            _context.SaveChanges();
        }

        public void Update(Program program)
        {
            _context.Programs.Update(program);
            _context.SaveChanges();
        }

        public void Delete(int programId)
        {
            var program = GetById(programId);
            if (program != null)
            {
                program.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}
