using LoanManagement.API.Common;
using LoanManagement.API.DTOs;

namespace LoanManagement.API.Services.Interfaces
{
    public interface IOfficerService
    {
        Task<ServiceResult<AssignedRequestsDto>> GetAssignedRequestsAsync(int userId);
        Task<ServiceResult> UpdateBackgroundVerificationAsync(int userId, int id, UpdateVerificationDto dto);
        Task<ServiceResult> UpdateLoanVerificationAsync(int userId, int id, UpdateVerificationDto dto);
        Task<ServiceResult<List<HelpReportDto>>> GetMyHelpReportsAsync(int userId);
        Task<ServiceResult<int>> RaiseHelpReportAsync(int userId, CreateHelpReportDto dto);
    }
}
