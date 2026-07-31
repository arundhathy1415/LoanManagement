using LoanManagement.API.Data;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;

namespace LoanManagement.API.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private IUserRepository? _users;
        private IRoleRepository? _roles;
        private ICustomerRepository? _customers;
        private ILoanOfficerRepository? _loanOfficers;
        private ILoanRequestRepository? _loanRequests;
        private IBackgroundVerificationRepository? _backgroundVerifications;
        private ILoanVerificationRepository? _loanVerifications;
        private IFeedbackQuestionRepository? _feedbackQuestions;
        private ICustomerFeedbackRepository? _customerFeedbacks;
        private IHelpReportRepository? _helpReports;
        private IGenericRepository<LoanType>? _loanTypes;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IRoleRepository Roles => _roles ??= new RoleRepository(_context);
        public ICustomerRepository Customers => _customers ??= new CustomerRepository(_context);
        public ILoanOfficerRepository LoanOfficers => _loanOfficers ??= new LoanOfficerRepository(_context);
        public ILoanRequestRepository LoanRequests => _loanRequests ??= new LoanRequestRepository(_context);
        public IBackgroundVerificationRepository BackgroundVerifications => _backgroundVerifications ??= new BackgroundVerificationRepository(_context);
        public ILoanVerificationRepository LoanVerifications => _loanVerifications ??= new LoanVerificationRepository(_context);
        public IFeedbackQuestionRepository FeedbackQuestions => _feedbackQuestions ??= new FeedbackQuestionRepository(_context);
        public ICustomerFeedbackRepository CustomerFeedbacks => _customerFeedbacks ??= new CustomerFeedbackRepository(_context);
        public IHelpReportRepository HelpReports => _helpReports ??= new HelpReportRepository(_context);
        public IGenericRepository<LoanType> LoanTypes => _loanTypes ??= new GenericRepository<LoanType>(_context);

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
