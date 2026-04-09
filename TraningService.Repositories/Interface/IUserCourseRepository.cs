using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IUserCourseRepository
    {
        UserCourse GetByCourseAndUser(int userId, int courseId);
        List<UserCourse> GetByUser(int userId);
        void Add(UserCourse userCourse);
        void Update(UserCourse userCourse);
        bool IsEnrolled(int userId, int courseId);
    }
}
