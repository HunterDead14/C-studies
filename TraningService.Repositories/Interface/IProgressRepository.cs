using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IProgressRepository
    {
        Progress GetByUserAndMaterial(int userId, int materialId);
        List<Progress> GetByCourseAndUser(int userId, int courseId);
        void Add(Progress progress);
        void Update(Progress progress);
        int GetCompletedCount(int userId, int courseId);
        int GetTotalMaterialsCount(int courseId);
    }
}
