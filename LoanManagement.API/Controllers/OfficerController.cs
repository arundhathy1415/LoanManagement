using LoanManagement.API.DTOs;
using LoanManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Officer")]
    public class OfficerController : ApiControllerBase
    {
        private readonly IOfficerService _officerService;

        public OfficerController(IOfficerService officerService)
        {
            _officerService = officerService;
        }

        // GET api/officer/assigned-requests
        // Returns both background-verification and loan-verification assignments for this officer.
        [HttpGet("assigned-requests")]
        public async Task<IActionResult> GetAssignedRequests()
            => FromResult(await _officerService.GetAssignedRequestsAsync(CurrentUserId));

        // PUT api/officer/background-verifications/{id}
        [HttpPut("background-verifications/{id}")]
        public async Task<IActionResult> UpdateBackgroundVerification(int id, UpdateVerificationDto dto)
            => FromResult(await _officerService.UpdateBackgroundVerificationAsync(CurrentUserId, id, dto));

        // PUT api/officer/loan-verifications/{id}
        [HttpPut("loan-verifications/{id}")]
        public async Task<IActionResult> UpdateLoanVerification(int id, UpdateVerificationDto dto)
            => FromResult(await _officerService.UpdateLoanVerificationAsync(CurrentUserId, id, dto));

        // GET api/officer/help
        [HttpGet("help")]
        public async Task<IActionResult> GetMyHelpReports()
            => FromResult(await _officerService.GetMyHelpReportsAsync(CurrentUserId));

        // POST api/officer/help
        [HttpPost("help")]
        public async Task<IActionResult> RaiseHelpReport(CreateHelpReportDto dto)
            => FromResult(await _officerService.RaiseHelpReportAsync(CurrentUserId, dto));
    }
}
