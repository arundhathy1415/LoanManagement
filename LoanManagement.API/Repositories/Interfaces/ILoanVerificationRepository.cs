using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface ILoanVerificationRepository : IGenericRepository<LoanVerification>
    {
        Task<List<LoanVerification>> GetAllDetailedAsync();
        Task<List<LoanVerification>> GetByOfficerIdDetailedAsync(int officerId);
        Task<LoanVerification?> GetByIdWithLoanRequestAsync(int id);

        /// <summary>Scoped lookup used by the Officer controller so an officer can only touch their own assignment.</summary>
        Task<LoanVerification?> GetByIdForOfficerAsync(int id, int officerId);
    }
}
