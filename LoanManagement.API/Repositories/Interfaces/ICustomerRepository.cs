using LoanManagement.API.Models;

namespace LoanManagement.API.Repositories.Interfaces
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<List<Customer>> GetAllWithUserAsync();
        Task<Customer?> GetByUserIdAsync(int userId);
    }
}
