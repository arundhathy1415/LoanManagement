using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class LoanVerificationRepository : GenericRepository<LoanVerification>, ILoanVerificationRepository
    {
        public LoanVerificationRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<LoanVerification>> GetAllDetailedAsync()
            => await DbSet
                .Include(lv => lv.LoanRequest).ThenInclude(lr => lr!.Customer).ThenInclude(c => c!.User)
                .Include(lv => lv.LoanRequest!.LoanType)
                .Include(lv => lv.Officer).ThenInclude(o => o!.User)
                .OrderByDescending(lv => lv.AssignedAt)
                .ToListAsync();

        public async Task<List<LoanVerification>> GetByOfficerIdDetailedAsync(int officerId)
            => await DbSet
                .Where(lv => lv.OfficerId == officerId)
                .Include(lv => lv.LoanRequest).ThenInclude(lr => lr!.Customer).ThenInclude(c => c!.User)
                .Include(lv => lv.LoanRequest!.LoanType)
                .OrderByDescending(lv => lv.AssignedAt)
                .ToListAsync();

        public async Task<LoanVerification?> GetByIdWithLoanRequestAsync(int id)
            => await DbSet.Include(lv => lv.LoanRequest).FirstOrDefaultAsync(lv => lv.Id == id);

        public async Task<LoanVerification?> GetByIdForOfficerAsync(int id, int officerId)
            => await DbSet.Include(lv => lv.LoanRequest)
                .FirstOrDefaultAsync(lv => lv.Id == id && lv.OfficerId == officerId);
    }
}
