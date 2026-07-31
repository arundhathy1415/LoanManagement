using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByEmailWithRoleAsync(string email)
            => await DbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);

        public async Task<User?> GetByIdWithRoleAsync(int id)
            => await DbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<bool> EmailExistsAsync(string email)
            => await DbSet.AnyAsync(u => u.Email == email);

        public async Task<int> CountByRoleAndStatusAsync(string roleName, string status)
            => await DbSet.CountAsync(u => u.Role!.Name == roleName && u.Status == status);
    }
}
