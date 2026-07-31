using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class FeedbackQuestionRepository : GenericRepository<FeedbackQuestion>, IFeedbackQuestionRepository
    {
        public FeedbackQuestionRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<FeedbackQuestion>> GetActiveAsync()
            => await DbSet.Where(q => q.Active).ToListAsync();
    }
}
