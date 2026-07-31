using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    /// <summary>
    /// Coordinates all repositories against a single DbContext instance so a business
    /// operation that touches several tables (e.g. approve a loan verification and
    /// update the parent loan request) commits as one atomic SaveChanges call.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        ICustomerRepository Customers { get; }
        ILoanOfficerRepository LoanOfficers { get; }
        ILoanRequestRepository LoanRequests { get; }
        IBackgroundVerificationRepository BackgroundVerifications { get; }
        ILoanVerificationRepository LoanVerifications { get; }
        IFeedbackQuestionRepository FeedbackQuestions { get; }
        ICustomerFeedbackRepository CustomerFeedbacks { get; }
        IHelpReportRepository HelpReports { get; }
        IGenericRepository<LoanType> LoanTypes { get; }

        Task<int> SaveChangesAsync();
    }
}
