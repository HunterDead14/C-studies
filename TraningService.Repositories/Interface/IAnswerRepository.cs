using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IAnswerRepository
    {
        Answer GetById(int answerId);
        List<Answer> GetByQuestion(int questionId);
        void Add(Answer answer);
        void Update(Answer answer);
        void Delete(int answerId);
    }
}
