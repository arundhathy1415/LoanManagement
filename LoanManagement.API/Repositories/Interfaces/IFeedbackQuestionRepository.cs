using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface IFeedbackQuestionRepository : IGenericRepository<FeedbackQuestion>
    {
        Task<List<FeedbackQuestion>> GetActiveAsync();
    }
}
