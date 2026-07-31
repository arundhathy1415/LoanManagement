using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<Customer>> GetAllWithUserAsync()
            => await DbSet.Include(c => c.User).ToListAsync();

        public async Task<Customer?> GetByUserIdAsync(int userId)
            => await DbSet.FirstOrDefaultAsync(c => c.UserId == userId);
    }
}
