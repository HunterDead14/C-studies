using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class AnswerRepository : IAnswerRepository
    {
        private readonly AppDbContext _context;

        public AnswerRepository(AppDbContext context)
        {
            _context = context;
        }

        public Answer GetById(int answerId)
        {
            return _context.Answers.Find(answerId);
        }

        public List<Answer> GetByQuestion(int questionId)
        {
            return _context.Answers
                .Where(a => a.QuestionId == questionId)
                .ToList();
        }

        public void Add(Answer answer)
        {
            _context.Answers.Add(answer);
            _context.SaveChanges();
        }

        public void Update(Answer answer)
        {
            _context.Answers.Update(answer);
            _context.SaveChanges();
        }

        public void Delete(int answerId)
        {
            var answer = GetById(answerId);
            if (answer != null)
            {
                _context.Answers.Remove(answer);
                _context.SaveChanges();
            }
        }
    }
}
