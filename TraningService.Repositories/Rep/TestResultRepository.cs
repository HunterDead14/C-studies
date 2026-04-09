using TrainingService.Data;
using TraningService.Repositories.Interface;
using Microsoft.EntityFrameworkCore;


public class TestResultRepository : ITestResultRepository
{
    private readonly AppDbContext _context;

    public TestResultRepository(AppDbContext context)
    {
        _context = context;
    }

    public TestResult GetById(int resultId)
    {
        return _context.TestResults
            .Include(tr => tr.Test)
            .Include(tr => tr.User)
            .Include(tr => tr.UserAnswers)
            .FirstOrDefault(tr => tr.ResultId == resultId);
    }

    public List<TestResult> GetByUser(int userId)
    {
        return _context.TestResults
            .Include(tr => tr.Test)
            .Where(tr => tr.UserId == userId)
            .OrderByDescending(tr => tr.CompletedAt)
            .ToList();
    }

    public TestResult GetByUserAndTest(int userId, int testId)
    {
        return _context.TestResults
            .Where(tr => tr.UserId == userId && tr.TestId == testId)
            .OrderByDescending(tr => tr.AttemptNumber)
            .FirstOrDefault();
    }

    public int GetAttemptCount(int userId, int testId)
    {
        return _context.TestResults
            .Count(tr => tr.UserId == userId && tr.TestId == testId);
    }

    public void Add(TestResult result)
    {
        _context.TestResults.Add(result);
        _context.SaveChanges();
    }

    public void Update(TestResult result)
    {
        _context.TestResults.Update(result);
        _context.SaveChanges();
    }
}