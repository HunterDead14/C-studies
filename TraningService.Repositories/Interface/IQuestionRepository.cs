using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IQuestionRepository
    {
        Question GetById(int questionId);
        List<Question> GetByTest(int testId);
        void Add(Question question);
        void Update(Question question);
        void Delete(int questionId);
    }
}
