using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class LoanRequestRepository : GenericRepository<LoanRequest>, ILoanRequestRepository
    {
        public LoanRequestRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<LoanRequest>> GetAllDetailedAsync()
            => await DbSet
                .Include(lr => lr.Customer).ThenInclude(c => c!.User)
                .Include(lr => lr.LoanType)
                .Include(lr => lr.AssignedOfficer).ThenInclude(o => o!.User)
                .OrderByDescending(lr => lr.CreatedAt)
                .ToListAsync();

        public async Task<List<LoanRequest>> GetByCustomerIdDetailedAsync(int customerId)
            => await DbSet
                .Where(lr => lr.CustomerId == customerId)
                .Include(lr => lr.LoanType)
                .Include(lr => lr.AssignedOfficer).ThenInclude(o => o!.User)
                .OrderByDescending(lr => lr.CreatedAt)
                .ToListAsync();

        public async Task<LoanRequest?> GetByIdWithBackgroundVerificationAsync(int id)
            => await DbSet.Include(lr => lr.BackgroundVerification)
                .FirstOrDefaultAsync(lr => lr.Id == id);

        public async Task<LoanRequest?> GetByIdWithLoanVerificationAsync(int id)
            => await DbSet.Include(lr => lr.LoanVerification)
                .Include(lr => lr.BackgroundVerification)
                .FirstOrDefaultAsync(lr => lr.Id == id);
    }
}
