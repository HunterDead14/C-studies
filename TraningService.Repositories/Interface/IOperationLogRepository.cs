using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;

namespace TraningService.Repositories.Interface
{
    public interface IOperationLogRepository
    {
        void Add(OperationLog log);
        List<OperationLog> GetAll();
        List<OperationLog> GetByUser(int userId);
        List<OperationLog> GetByDateRange(DateTime from, DateTime to);
        List<OperationLog> GetByType(string operationType);
    }
}
