using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class BackgroundVerificationRepository : GenericRepository<BackgroundVerification>, IBackgroundVerificationRepository
    {
        public BackgroundVerificationRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<BackgroundVerification>> GetAllDetailedAsync()
            => await DbSet
                .Include(bv => bv.LoanRequest).ThenInclude(lr => lr!.Customer).ThenInclude(c => c!.User)
                .Include(bv => bv.LoanRequest!.LoanType)
                .Include(bv => bv.Officer).ThenInclude(o => o!.User)
                .OrderByDescending(bv => bv.AssignedAt)
                .ToListAsync();

        public async Task<List<BackgroundVerification>> GetByOfficerIdDetailedAsync(int officerId)
            => await DbSet
                .Where(bv => bv.OfficerId == officerId)
                .Include(bv => bv.LoanRequest).ThenInclude(lr => lr!.Customer).ThenInclude(c => c!.User)
                .Include(bv => bv.LoanRequest!.LoanType)
                .OrderByDescending(bv => bv.AssignedAt)
                .ToListAsync();

        public async Task<BackgroundVerification?> GetByIdWithLoanRequestAsync(int id)
            => await DbSet.Include(bv => bv.LoanRequest).ThenInclude(lr => lr!.LoanVerification)
                .FirstOrDefaultAsync(bv => bv.Id == id);

        public async Task<BackgroundVerification?> GetByIdForOfficerAsync(int id, int officerId)
            => await DbSet.Include(bv => bv.LoanRequest).ThenInclude(lr => lr!.LoanVerification)
                .FirstOrDefaultAsync(bv => bv.Id == id && bv.OfficerId == officerId);
    }
}
