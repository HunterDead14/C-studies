using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using Microsoft.EntityFrameworkCore;


namespace TraningService.Repositories.Interface
{
    public interface ITestRepository
    {
        Tests GetById(int testId);
        List<Tests> GetByCourse(int courseId);
        void Add(Tests test);
        void Update(Tests test);
        void Delete(int testId);
    }
}
