using System;
using System.Collections.Generic;
using System.Text;
using TrainingService.Data;
using TraningService.Repositories.Interface;

namespace TraningService.Repositories.Rep
{
    public class OperationLogRepository: IOperationLogRepository
    {
        private readonly AppDbContext _context;

        public OperationLogRepository(AppDbContext context)
        {
            _context = context;
        }


        public void Add(OperationLog log)
        {
            _context.OperationLogs.Add(log);
            _context.SaveChanges();
        }

        public List<OperationLog> GetAll()
        {
            return _context.OperationLogs
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }
        public List<OperationLog> GetByUser(int userId)
        {
            return _context.OperationLogs
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }
        public List<OperationLog> GetByDateRange(DateTime from, DateTime to)
        {
            return _context.OperationLogs
                .Where(l => l.Timestamp >= from && l.Timestamp <= to)
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }


        public List<OperationLog> GetByType(string operationType)
        {
            return _context.OperationLogs
                .Where(l => l.OperationType == operationType)
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }

    }
}
