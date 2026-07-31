using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface IBackgroundVerificationRepository : IGenericRepository<BackgroundVerification>
    {
        Task<List<BackgroundVerification>> GetAllDetailedAsync();
        Task<List<BackgroundVerification>> GetByOfficerIdDetailedAsync(int officerId);

        /// <summary>Admin lookup that includes the parent LoanRequest so its Status can be synced.</summary>
        Task<BackgroundVerification?> GetByIdWithLoanRequestAsync(int id);

        /// <summary>Scoped lookup used by the Officer controller so an officer can only touch their own assignment. Includes the parent LoanRequest so its Status can be synced.</summary>
        Task<BackgroundVerification?> GetByIdForOfficerAsync(int id, int officerId);
    }
}
