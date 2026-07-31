using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface ILoanRequestRepository : IGenericRepository<LoanRequest>
    {
        /// <summary>All loan requests with customer/loan-type/officer details, newest first (Admin view).</summary>
        Task<List<LoanRequest>> GetAllDetailedAsync();

        /// <summary>A single customer's loan requests with loan-type/officer details, newest first.</summary>
        Task<List<LoanRequest>> GetByCustomerIdDetailedAsync(int customerId);

        Task<LoanRequest?> GetByIdWithBackgroundVerificationAsync(int id);
        Task<LoanRequest?> GetByIdWithLoanVerificationAsync(int id);
    }
}
