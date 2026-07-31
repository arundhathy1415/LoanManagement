using LoanManagement.API.Common;
using LoanManagement.API.DTOs;

namespace LoanManagement.API.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<ServiceResult<List<LoanTypeDto>>> GetLoanTypesAsync();
        Task<ServiceResult<int>> ApplyLoanAsync(int userId, ApplyLoanDto dto);
        Task<ServiceResult<List<LoanRequestDto>>> GetMyLoanRequestsAsync(int userId);
        Task<ServiceResult<List<HelpReportDto>>> GetMyHelpReportsAsync(int userId);
        Task<ServiceResult<int>> RaiseHelpReportAsync(int userId, CreateHelpReportDto dto);
        Task<ServiceResult<List<FeedbackQuestionDto>>> GetActiveFeedbackQuestionsAsync();
        Task<ServiceResult> SubmitFeedbackAsync(int userId, SubmitFeedbackDto dto);
    }
}
