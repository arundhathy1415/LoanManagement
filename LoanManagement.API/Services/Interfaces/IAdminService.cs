using LoanManagement.API.Common;
using LoanManagement.API.DTOs;

namespace LoanManagement.API.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ServiceResult<DashboardStatsDto>> GetDashboardAsync();

        Task<ServiceResult<List<UserListItemDto>>> GetCustomersAsync();
        Task<ServiceResult> UpdateCustomerStatusAsync(int userId, ApproveRejectDto dto);

        Task<ServiceResult<List<UserListItemDto>>> GetOfficersAsync();
        Task<ServiceResult> UpdateOfficerStatusAsync(int userId, ApproveRejectDto dto);

        Task<ServiceResult<List<LoanRequestDto>>> GetLoanRequestsAsync();
        Task<ServiceResult> AssignBackgroundVerificationAsync(int loanRequestId, AssignOfficerDto dto);
        Task<ServiceResult> AssignLoanVerificationAsync(int loanRequestId, AssignOfficerDto dto);

        Task<ServiceResult<List<VerificationDto>>> GetBackgroundVerificationsAsync();
        Task<ServiceResult> UpdateBackgroundVerificationAsync(int id, UpdateVerificationDto dto);
        Task<ServiceResult> DeleteBackgroundVerificationAsync(int id);

        Task<ServiceResult<List<VerificationDto>>> GetLoanVerificationsAsync();
        Task<ServiceResult> UpdateLoanVerificationAsync(int id, UpdateVerificationDto dto);
        Task<ServiceResult> DeleteLoanVerificationAsync(int id);

        Task<ServiceResult<List<HelpReportDto>>> GetHelpReportsAsync();
        Task<ServiceResult> UpdateHelpReportAsync(int id, UpdateHelpReportDto dto);

        Task<ServiceResult<List<FeedbackQuestionDto>>> GetFeedbackQuestionsAsync();
        Task<ServiceResult<FeedbackQuestionDto>> CreateFeedbackQuestionAsync(CreateFeedbackQuestionDto dto);
        Task<ServiceResult> UpdateFeedbackQuestionAsync(int id, FeedbackQuestionDto dto);

        Task<ServiceResult<List<CustomerFeedbackDto>>> GetCustomerFeedbackAsync();

        Task<ServiceResult<List<LoanTypeDto>>> GetLoanTypesAsync();
    }
}
