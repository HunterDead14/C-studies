using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using Microsoft.EntityFrameworkCore;

using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class UserAnswerRepository : IUserAnswerRepository
    {
        private readonly AppDbContext _context;

        public UserAnswerRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(UserAnswer userAnswer)
        {
            _context.UserAnswers.Add(userAnswer);
            _context.SaveChanges();
        }

        public List<UserAnswer> GetByResult(int resultId)
        {
            return _context.UserAnswers
                .Include(ua => ua.Question)
                .Include(ua => ua.Answer)
                .Where(ua => ua.ResultId == resultId)
                .ToList();
        }
    }
}
