using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IUserAnswerRepository
    {
        void Add(UserAnswer userAnswer);
        List<UserAnswer> GetByResult(int resultId);
    }
}

