using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface IHelpReportRepository : IGenericRepository<HelpReport>
    {
        Task<List<HelpReport>> GetAllDetailedAsync();
        Task<List<HelpReport>> GetByCustomerIdAsync(int customerId);
        Task<List<HelpReport>> GetByOfficerIdAsync(int officerId);
    }
}
