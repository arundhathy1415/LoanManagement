using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class LoanOfficerRepository : GenericRepository<LoanOfficer>, ILoanOfficerRepository
    {
        public LoanOfficerRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<LoanOfficer>> GetAllWithUserAsync()
            => await DbSet.Include(o => o.User).ToListAsync();

        public async Task<LoanOfficer?> GetByUserIdAsync(int userId)
            => await DbSet.FirstOrDefaultAsync(o => o.UserId == userId);
    }
}
