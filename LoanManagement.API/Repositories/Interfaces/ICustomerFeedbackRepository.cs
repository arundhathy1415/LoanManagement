using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface ICustomerFeedbackRepository : IGenericRepository<CustomerFeedback>
    {
        Task<List<CustomerFeedback>> GetAllDetailedAsync();
    }
}
