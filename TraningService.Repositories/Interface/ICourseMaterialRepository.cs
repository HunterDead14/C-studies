using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface ICourseMaterialRepository
    {
        CourseMaterial GetById(int materialId);
        List<CourseMaterial> GetByCourse(int courseId);
        void Add(CourseMaterial material);
        void Update(CourseMaterial material);
        void Delete(int materialId);
        void UpdateOrder(int materialId, int newOrder);
    }
}
