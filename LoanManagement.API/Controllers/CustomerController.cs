using LoanManagement.API.DTOs;
using LoanManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ApiControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET api/customer/loan-types  (needed to populate the apply-loan form)
        [HttpGet("loan-types")]
        public async Task<IActionResult> GetLoanTypes()
            => FromResult(await _customerService.GetLoanTypesAsync());

        // POST api/customer/loan-requests
        [HttpPost("loan-requests")]
        public async Task<IActionResult> ApplyLoan(ApplyLoanDto dto)
            => FromResult(await _customerService.ApplyLoanAsync(CurrentUserId, dto));

        // GET api/customer/loan-requests
        [HttpGet("loan-requests")]
        public async Task<IActionResult> GetMyLoanRequests()
            => FromResult(await _customerService.GetMyLoanRequestsAsync(CurrentUserId));

        // GET api/customer/help
        [HttpGet("help")]
        public async Task<IActionResult> GetMyHelpReports()
            => FromResult(await _customerService.GetMyHelpReportsAsync(CurrentUserId));

        // POST api/customer/help
        [HttpPost("help")]
        public async Task<IActionResult> RaiseHelpReport(CreateHelpReportDto dto)
            => FromResult(await _customerService.RaiseHelpReportAsync(CurrentUserId, dto));

        // GET api/customer/feedback-questions
        [HttpGet("feedback-questions")]
        public async Task<IActionResult> GetActiveFeedbackQuestions()
            => FromResult(await _customerService.GetActiveFeedbackQuestionsAsync());

        // POST api/customer/feedback
        [HttpPost("feedback")]
        public async Task<IActionResult> SubmitFeedback(SubmitFeedbackDto dto)
            => FromResult(await _customerService.SubmitFeedbackAsync(CurrentUserId, dto));
    }
}
