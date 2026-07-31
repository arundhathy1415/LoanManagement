using LoanManagement.API.Common;
using LoanManagement.API.DTOs;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using LoanManagement.API.Services.Interfaces;

namespace LoanManagement.API.Services
{
    public class OfficerService : IOfficerService
    {
        private readonly IUnitOfWork _uow;

        public OfficerService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        private async Task<LoanOfficer?> GetCurrentOfficerAsync(int userId)
            => await _uow.LoanOfficers.GetByUserIdAsync(userId);

        public async Task<ServiceResult<AssignedRequestsDto>> GetAssignedRequestsAsync(int userId)
        {
            var officer = await GetCurrentOfficerAsync(userId);
            if (officer == null) return ServiceResult<AssignedRequestsDto>.NotFound("Officer profile not found.");

            var backgroundList = await _uow.BackgroundVerifications.GetByOfficerIdDetailedAsync(officer.Id);
            var loanVerificationList = await _uow.LoanVerifications.GetByOfficerIdDetailedAsync(officer.Id);

            var result = new AssignedRequestsDto
            {
                BackgroundVerifications = backgroundList.Select(bv => new VerificationDto
                {
                    Id = bv.Id,
                    LoanRequestId = bv.LoanRequestId,
                    CustomerName = bv.LoanRequest!.Customer!.User!.FullName,
                    LoanTypeName = bv.LoanRequest.LoanType!.Name,
                    Amount = bv.LoanRequest.Amount,
                    OfficerName = string.Empty,
                    Status = bv.Status,
                    Remarks = bv.Remarks,
                    AssignedAt = bv.AssignedAt,
                    UpdatedAt = bv.UpdatedAt
                }).ToList(),
                LoanVerifications = loanVerificationList.Select(lv => new VerificationDto
                {
                    Id = lv.Id,
                    LoanRequestId = lv.LoanRequestId,
                    CustomerName = lv.LoanRequest!.Customer!.User!.FullName,
                    LoanTypeName = lv.LoanRequest.LoanType!.Name,
                    Amount = lv.LoanRequest.Amount,
                    OfficerName = string.Empty,
                    Status = lv.Status,
                    Remarks = lv.Remarks,
                    AssignedAt = lv.AssignedAt,
                    UpdatedAt = lv.UpdatedAt
                }).ToList()
            };

            return ServiceResult<AssignedRequestsDto>.Ok(result);
        }

        public async Task<ServiceResult> UpdateBackgroundVerificationAsync(int userId, int id, UpdateVerificationDto dto)
        {
            if (dto.Status != "Pending" && dto.Status != "Verified" && dto.Status != "Rejected")
                return ServiceResult.BadRequest("Status must be one of: Pending, Verified, Rejected.");

            var officer = await GetCurrentOfficerAsync(userId);
            if (officer == null) return ServiceResult.NotFound("Officer profile not found.");

            var bv = await _uow.BackgroundVerifications.GetByIdForOfficerAsync(id, officer.Id);
            if (bv == null) return ServiceResult.NotFound("Assignment not found.");

            if (bv.LoanRequest!.LoanVerification != null)
                return ServiceResult.BadRequest("Background verification cannot be changed once loan verification has been assigned.");

            bv.Status = dto.Status;
            bv.Remarks = dto.Remarks;
            bv.UpdatedAt = DateTime.UtcNow;

            // Reflect the outcome on the parent loan request so the pipeline actually progresses.
            if (dto.Status == "Verified") bv.LoanRequest!.Status = "BackgroundVerified";
            else if (dto.Status == "Rejected") bv.LoanRequest!.Status = "Rejected";

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Background verification updated.");
        }

        public async Task<ServiceResult> UpdateLoanVerificationAsync(int userId, int id, UpdateVerificationDto dto)
        {
            if (dto.Status != "Pending" && dto.Status != "Approved" && dto.Status != "Rejected")
                return ServiceResult.BadRequest("Status must be one of: Pending, Approved, Rejected.");

            var officer = await GetCurrentOfficerAsync(userId);
            if (officer == null) return ServiceResult.NotFound("Officer profile not found.");

            var lv = await _uow.LoanVerifications.GetByIdForOfficerAsync(id, officer.Id);
            if (lv == null) return ServiceResult.NotFound("Assignment not found.");

            lv.Status = dto.Status;
            lv.Remarks = dto.Remarks;
            lv.UpdatedAt = DateTime.UtcNow;

            if (dto.Status == "Approved") lv.LoanRequest!.Status = "Approved";
            else if (dto.Status == "Rejected") lv.LoanRequest!.Status = "Rejected";

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Loan verification updated.");
        }

        public async Task<ServiceResult<List<HelpReportDto>>> GetMyHelpReportsAsync(int userId)
        {
            var officer = await GetCurrentOfficerAsync(userId);
            if (officer == null) return ServiceResult<List<HelpReportDto>>.NotFound("Officer profile not found.");

            var reports = await _uow.HelpReports.GetByOfficerIdAsync(officer.Id);
            var dtos = reports.Select(h => new HelpReportDto
            {
                Id = h.Id,
                RaisedBy = string.Empty,
                RaisedByRole = "Officer",
                Subject = h.Subject,
                Message = h.Message,
                Status = h.Status,
                AdminResponse = h.AdminResponse,
                CreatedAt = h.CreatedAt,
                UpdatedAt = h.UpdatedAt
            }).ToList();

            return ServiceResult<List<HelpReportDto>>.Ok(dtos);
        }

        public async Task<ServiceResult<int>> RaiseHelpReportAsync(int userId, CreateHelpReportDto dto)
        {
            var officer = await GetCurrentOfficerAsync(userId);
            if (officer == null) return ServiceResult<int>.NotFound("Officer profile not found.");

            var help = new HelpReport
            {
                OfficerId = officer.Id,
                Subject = dto.Subject,
                Message = dto.Message,
                Status = "Open"
            };

            await _uow.HelpReports.AddAsync(help);
            await _uow.SaveChangesAsync();

            return ServiceResult<int>.Created(help.Id, "Help request submitted.");
        }
    }
}
