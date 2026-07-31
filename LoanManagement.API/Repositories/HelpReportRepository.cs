using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class HelpReportRepository : GenericRepository<HelpReport>, IHelpReportRepository
    {
        public HelpReportRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<HelpReport>> GetAllDetailedAsync()
            => await DbSet
                .Include(h => h.Customer).ThenInclude(c => c!.User)
                .Include(h => h.Officer).ThenInclude(o => o!.User)
                .OrderByDescending(h => h.CreatedAt)
                .ToListAsync();

        public async Task<List<HelpReport>> GetByCustomerIdAsync(int customerId)
            => await DbSet.Where(h => h.CustomerId == customerId)
                .OrderByDescending(h => h.CreatedAt)
                .ToListAsync();

        public async Task<List<HelpReport>> GetByOfficerIdAsync(int officerId)
            => await DbSet.Where(h => h.OfficerId == officerId)
                .OrderByDescending(h => h.CreatedAt)
                .ToListAsync();
    }
}
