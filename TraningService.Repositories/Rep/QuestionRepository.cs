using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace TraningService.Repositories.Rep
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly AppDbContext _context;

        public QuestionRepository(AppDbContext context)
        {
            _context = context;
        }

        public Question GetById(int questionId)
        {
            return _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefault(q => q.QuestionId == questionId);
        }

        public List<Question> GetByTest(int testId)
        {
            return _context.Questions
                .Include(q => q.Answers)
                .Where(q => q.TestId == testId)
                .OrderBy(q => q.OrderNumber)
                .ToList();
        }

        public void Add(Question question)
        {
            _context.Questions.Add(question);
            _context.SaveChanges();
        }

        public void Update(Question question)
        {
            _context.Questions.Update(question);
            _context.SaveChanges();
        }

        public void Delete(int questionId)
        {
            var question = GetById(questionId);
            if (question != null)
            {
                _context.Questions.Remove(question);
                _context.SaveChanges();
            }
        }
    }

}
