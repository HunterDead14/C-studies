using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface ITestResultRepository
    {
        TestResult GetById(int resultId);
        List<TestResult> GetByUser(int userId);
        TestResult GetByUserAndTest(int userId, int testId);
        int GetAttemptCount(int userId, int testId);
        void Add(TestResult result);
        void Update(TestResult result);
    }

}
