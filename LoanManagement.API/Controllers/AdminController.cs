using LoanManagement.API.DTOs;
using LoanManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ApiControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // ---------- Dashboard ----------
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
            => FromResult(await _adminService.GetDashboardAsync());

        // ---------- Customers ----------
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
            => FromResult(await _adminService.GetCustomersAsync());

        [HttpPut("customers/{userId}/status")]
        public async Task<IActionResult> UpdateCustomerStatus(int userId, ApproveRejectDto dto)
            => FromResult(await _adminService.UpdateCustomerStatusAsync(userId, dto));

        // ---------- Officers ----------
        [HttpGet("officers")]
        public async Task<IActionResult> GetOfficers()
            => FromResult(await _adminService.GetOfficersAsync());

        [HttpPut("officers/{userId}/status")]
        public async Task<IActionResult> UpdateOfficerStatus(int userId, ApproveRejectDto dto)
            => FromResult(await _adminService.UpdateOfficerStatusAsync(userId, dto));

        // ---------- Loan Requests ----------
        [HttpGet("loan-requests")]
        public async Task<IActionResult> GetLoanRequests()
            => FromResult(await _adminService.GetLoanRequestsAsync());

        // Assign an officer for background verification (creates the BackgroundVerification record)
        [HttpPost("loan-requests/{loanRequestId}/assign-background-verification")]
        public async Task<IActionResult> AssignBackgroundVerification(int loanRequestId, AssignOfficerDto dto)
            => FromResult(await _adminService.AssignBackgroundVerificationAsync(loanRequestId, dto));

        // Assign an officer for loan verification (creates the LoanVerification record)
        [HttpPost("loan-requests/{loanRequestId}/assign-loan-verification")]
        public async Task<IActionResult> AssignLoanVerification(int loanRequestId, AssignOfficerDto dto)
            => FromResult(await _adminService.AssignLoanVerificationAsync(loanRequestId, dto));

        // ---------- Background Verification list ----------
        [HttpGet("background-verifications")]
        public async Task<IActionResult> GetBackgroundVerifications()
            => FromResult(await _adminService.GetBackgroundVerificationsAsync());

        [HttpPut("background-verifications/{id}")]
        public async Task<IActionResult> UpdateBackgroundVerification(int id, UpdateVerificationDto dto)
            => FromResult(await _adminService.UpdateBackgroundVerificationAsync(id, dto));

        [HttpDelete("background-verifications/{id}")]
        public async Task<IActionResult> DeleteBackgroundVerification(int id)
            => FromResult(await _adminService.DeleteBackgroundVerificationAsync(id));

        // ---------- Loan Verification list ----------
        [HttpGet("loan-verifications")]
        public async Task<IActionResult> GetLoanVerifications()
            => FromResult(await _adminService.GetLoanVerificationsAsync());

        [HttpPut("loan-verifications/{id}")]
        public async Task<IActionResult> UpdateLoanVerification(int id, UpdateVerificationDto dto)
            => FromResult(await _adminService.UpdateLoanVerificationAsync(id, dto));

        [HttpDelete("loan-verifications/{id}")]
        public async Task<IActionResult> DeleteLoanVerification(int id)
            => FromResult(await _adminService.DeleteLoanVerificationAsync(id));

        // ---------- Help Reports ----------
        [HttpGet("help-reports")]
        public async Task<IActionResult> GetHelpReports()
            => FromResult(await _adminService.GetHelpReportsAsync());

        [HttpPut("help-reports/{id}")]
        public async Task<IActionResult> UpdateHelpReport(int id, UpdateHelpReportDto dto)
            => FromResult(await _adminService.UpdateHelpReportAsync(id, dto));

        // ---------- Feedback Questions ----------
        [HttpGet("feedback-questions")]
        public async Task<IActionResult> GetFeedbackQuestions()
            => FromResult(await _adminService.GetFeedbackQuestionsAsync());

        [HttpPost("feedback-questions")]
        public async Task<IActionResult> CreateFeedbackQuestion(CreateFeedbackQuestionDto dto)
            => FromResult(await _adminService.CreateFeedbackQuestionAsync(dto));

        [HttpPut("feedback-questions/{id}")]
        public async Task<IActionResult> UpdateFeedbackQuestion(int id, FeedbackQuestionDto dto)
            => FromResult(await _adminService.UpdateFeedbackQuestionAsync(id, dto));

        // ---------- Customer Feedback (view only) ----------
        [HttpGet("customer-feedback")]
        public async Task<IActionResult> GetCustomerFeedback()
            => FromResult(await _adminService.GetCustomerFeedbackAsync());

        // ---------- Loan Types (supporting data admin can manage) ----------
        [HttpGet("loan-types")]
        public async Task<IActionResult> GetLoanTypes()
            => FromResult(await _adminService.GetLoanTypesAsync());
    }
}
