using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        /// <summary>Used at login - needs the Role navigation loaded to build JWT claims.</summary>
        Task<User?> GetByEmailWithRoleAsync(string email);

        /// <summary>Used for profile screens - needs the Role navigation loaded.</summary>
        Task<User?> GetByIdWithRoleAsync(int id);

        Task<bool> EmailExistsAsync(string email);

        Task<int> CountByRoleAndStatusAsync(string roleName, string status);
    }
}
