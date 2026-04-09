using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface ICourseRepository
    {
        Course GetById(int courseId);
        List<Course> GetAll();
        List<Course> GetByStatus(string status);
        List<Course> GetByTrainer(int trainerId);
        List<Course> GetByProgram(int programId);
        void Add(Course course);
        void Update(Course course);
        void Delete(int courseId);
    }
}
