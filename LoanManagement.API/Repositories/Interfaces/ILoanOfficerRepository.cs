using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface ILoanOfficerRepository : IGenericRepository<LoanOfficer>
    {
        Task<List<LoanOfficer>> GetAllWithUserAsync();
        Task<LoanOfficer?> GetByUserIdAsync(int userId);
    }
}
