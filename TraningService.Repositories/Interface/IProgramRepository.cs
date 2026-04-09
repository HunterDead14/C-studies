using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IProgramRepository
    {
        Program GetById(int programId);
        List<Program> GetAll();
        List<Program> GetActive();
        void Add(Program program);
        void Update(Program program);
        void Delete(int programId);
    }
}
