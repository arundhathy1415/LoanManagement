using LoanManagement.API.Models;

namespace LoanManagement.API.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
