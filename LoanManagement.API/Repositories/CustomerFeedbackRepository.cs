using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class CustomerFeedbackRepository : GenericRepository<CustomerFeedback>, ICustomerFeedbackRepository
    {
        public CustomerFeedbackRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<CustomerFeedback>> GetAllDetailedAsync()
            => await DbSet
                .Include(cf => cf.Customer).ThenInclude(c => c!.User)
                .Include(cf => cf.FeedbackQuestion)
                .OrderByDescending(cf => cf.CreatedAt)
                .ToListAsync();
    }
}
