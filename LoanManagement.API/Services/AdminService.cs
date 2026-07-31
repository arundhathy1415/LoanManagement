using LoanManagement.API.Common;
using LoanManagement.API.DTOs;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using LoanManagement.API.Services.Interfaces;

namespace LoanManagement.API.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uow;

        public AdminService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // ---------- Dashboard ----------
        public async Task<ServiceResult<DashboardStatsDto>> GetDashboardAsync()
        {
            var stats = new DashboardStatsDto
            {
                TotalCustomers = await _uow.Customers.CountAsync(),
                PendingCustomers = await _uow.Users.CountByRoleAndStatusAsync("Customer", "Pending"),
                TotalOfficers = await _uow.LoanOfficers.CountAsync(),
                PendingOfficers = await _uow.Users.CountByRoleAndStatusAsync("Officer", "Pending"),
                TotalLoanRequests = await _uow.LoanRequests.CountAsync(),
                PendingLoanRequests = await _uow.LoanRequests.CountAsync(lr => lr.Status == "Pending"),
                OpenHelpReports = await _uow.HelpReports.CountAsync(h => h.Status == "Open")
            };

            return ServiceResult<DashboardStatsDto>.Ok(stats);
        }

        // ---------- Customers ----------
        public async Task<ServiceResult<List<UserListItemDto>>> GetCustomersAsync()
        {
            var customers = await _uow.Customers.GetAllWithUserAsync();
            var list = customers.Select(MapToUserListItem).ToList();
            return ServiceResult<List<UserListItemDto>>.Ok(list);
        }

        public async Task<ServiceResult> UpdateCustomerStatusAsync(int userId, ApproveRejectDto dto)
        {
            var user = await _uow.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Role!.Name == "Customer");
            if (user == null) return ServiceResult.NotFound("Customer not found.");

            user.Status = dto.Status;
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok($"Customer {dto.Status.ToLower()}.");
        }

        // ---------- Officers ----------
        public async Task<ServiceResult<List<UserListItemDto>>> GetOfficersAsync()
        {
            var officers = await _uow.LoanOfficers.GetAllWithUserAsync();
            var list = officers.Select(o => new UserListItemDto
            {
                Id = o.Id,
                UserId = o.UserId,
                FullName = o.User!.FullName,
                Email = o.User.Email,
                Phone = o.User.Phone,
                Status = o.User.Status,
                CreatedAt = o.User.CreatedAt
            }).ToList();

            return ServiceResult<List<UserListItemDto>>.Ok(list);
        }

        public async Task<ServiceResult> UpdateOfficerStatusAsync(int userId, ApproveRejectDto dto)
        {
            var user = await _uow.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Role!.Name == "Officer");
            if (user == null) return ServiceResult.NotFound("Officer not found.");

            user.Status = dto.Status;
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok($"Officer {dto.Status.ToLower()}.");
        }

        // ---------- Loan Requests ----------
        public async Task<ServiceResult<List<LoanRequestDto>>> GetLoanRequestsAsync()
        {
            var requests = await _uow.LoanRequests.GetAllDetailedAsync();
            var list = requests.Select(MapToLoanRequestDto).ToList();
            return ServiceResult<List<LoanRequestDto>>.Ok(list);
        }

        public async Task<ServiceResult> AssignBackgroundVerificationAsync(int loanRequestId, AssignOfficerDto dto)
        {
            var loanRequest = await _uow.LoanRequests.GetByIdWithBackgroundVerificationAsync(loanRequestId);
            if (loanRequest == null) return ServiceResult.NotFound("Loan request not found.");

            var officer = await _uow.LoanOfficers.GetByIdAsync(dto.OfficerId);
            if (officer == null) return ServiceResult.NotFound("Officer not found.");

            if (loanRequest.BackgroundVerification != null)
                return ServiceResult.BadRequest("Background verification already assigned for this request.");

            if (loanRequest.Status != "Pending")
                return ServiceResult.BadRequest("Background verification can only be assigned while the loan request is Pending.");

            await _uow.BackgroundVerifications.AddAsync(new BackgroundVerification
            {
                LoanRequestId = loanRequestId,
                OfficerId = dto.OfficerId,
                Status = "Pending"
            });

            loanRequest.AssignedOfficerId = dto.OfficerId;
            loanRequest.Status = "OfficerAssigned";

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Officer assigned for background verification.");
        }

        public async Task<ServiceResult> AssignLoanVerificationAsync(int loanRequestId, AssignOfficerDto dto)
        {
            var loanRequest = await _uow.LoanRequests.GetByIdWithLoanVerificationAsync(loanRequestId);
            if (loanRequest == null) return ServiceResult.NotFound("Loan request not found.");

            var officer = await _uow.LoanOfficers.GetByIdAsync(dto.OfficerId);
            if (officer == null) return ServiceResult.NotFound("Officer not found.");

            if (loanRequest.LoanVerification != null)
                return ServiceResult.BadRequest("Loan verification already assigned for this request.");

            if (loanRequest.BackgroundVerification == null)
                return ServiceResult.BadRequest("Assign and complete background verification before assigning loan verification.");

            if (loanRequest.BackgroundVerification.Status != "Verified")
                return ServiceResult.BadRequest("Loan verification can only be assigned once background verification has been Verified.");

            await _uow.LoanVerifications.AddAsync(new LoanVerification
            {
                LoanRequestId = loanRequestId,
                OfficerId = dto.OfficerId,
                Status = "Pending"
            });

            loanRequest.Status = "LoanVerificationAssigned";

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Officer assigned for loan verification.");
        }

        // ---------- Background Verifications ----------
        public async Task<ServiceResult<List<VerificationDto>>> GetBackgroundVerificationsAsync()
        {
            var list = await _uow.BackgroundVerifications.GetAllDetailedAsync();
            var dtos = list.Select(bv => new VerificationDto
            {
                Id = bv.Id,
                LoanRequestId = bv.LoanRequestId,
                CustomerName = bv.LoanRequest!.Customer!.User!.FullName,
                LoanTypeName = bv.LoanRequest.LoanType!.Name,
                Amount = bv.LoanRequest.Amount,
                OfficerName = bv.Officer!.User!.FullName,
                Status = bv.Status,
                Remarks = bv.Remarks,
                AssignedAt = bv.AssignedAt,
                UpdatedAt = bv.UpdatedAt
            }).ToList();

            return ServiceResult<List<VerificationDto>>.Ok(dtos);
        }

        public async Task<ServiceResult> UpdateBackgroundVerificationAsync(int id, UpdateVerificationDto dto)
        {
            if (dto.Status != "Pending" && dto.Status != "Verified" && dto.Status != "Rejected")
                return ServiceResult.BadRequest("Status must be one of: Pending, Verified, Rejected.");

            var bv = await _uow.BackgroundVerifications.GetByIdWithLoanRequestAsync(id);
            if (bv == null) return ServiceResult.NotFound("Background verification not found.");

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

        public async Task<ServiceResult> DeleteBackgroundVerificationAsync(int id)
        {
            var bv = await _uow.BackgroundVerifications.GetByIdWithLoanRequestAsync(id);
            if (bv == null) return ServiceResult.NotFound("Background verification not found.");

            if (bv.LoanRequest?.LoanVerification != null)
                return ServiceResult.BadRequest("Background verification cannot be deleted once loan verification has been assigned.");

            // Deleting the record removes evidence of the assignment, so reset the parent
            // loan request back to Pending rather than leaving it stuck on a stale status.
            if (bv.LoanRequest != null)
            {
                bv.LoanRequest.Status = "Pending";
                bv.LoanRequest.AssignedOfficerId = null;
            }

            _uow.BackgroundVerifications.Remove(bv);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Background verification deleted.");
        }

        // ---------- Loan Verifications ----------
        public async Task<ServiceResult<List<VerificationDto>>> GetLoanVerificationsAsync()
        {
            var list = await _uow.LoanVerifications.GetAllDetailedAsync();
            var dtos = list.Select(lv => new VerificationDto
            {
                Id = lv.Id,
                LoanRequestId = lv.LoanRequestId,
                CustomerName = lv.LoanRequest!.Customer!.User!.FullName,
                LoanTypeName = lv.LoanRequest.LoanType!.Name,
                Amount = lv.LoanRequest.Amount,
                OfficerName = lv.Officer!.User!.FullName,
                Status = lv.Status,
                Remarks = lv.Remarks,
                AssignedAt = lv.AssignedAt,
                UpdatedAt = lv.UpdatedAt
            }).ToList();

            return ServiceResult<List<VerificationDto>>.Ok(dtos);
        }

        public async Task<ServiceResult> UpdateLoanVerificationAsync(int id, UpdateVerificationDto dto)
        {
            if (dto.Status != "Pending" && dto.Status != "Approved" && dto.Status != "Rejected")
                return ServiceResult.BadRequest("Status must be one of: Pending, Approved, Rejected.");

            var lv = await _uow.LoanVerifications.GetByIdWithLoanRequestAsync(id);
            if (lv == null) return ServiceResult.NotFound("Loan verification not found.");

            lv.Status = dto.Status;
            lv.Remarks = dto.Remarks;
            lv.UpdatedAt = DateTime.UtcNow;

            // Reflect the final decision back on the parent loan request
            if (dto.Status == "Approved") lv.LoanRequest!.Status = "Approved";
            else if (dto.Status == "Rejected") lv.LoanRequest!.Status = "Rejected";

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Loan verification updated.");
        }

        public async Task<ServiceResult> DeleteLoanVerificationAsync(int id)
        {
            var lv = await _uow.LoanVerifications.GetByIdWithLoanRequestAsync(id);
            if (lv == null) return ServiceResult.NotFound("Loan verification not found.");

            // Background verification is still Verified at this point, so drop the
            // loan request back to that stage rather than leaving a stale status.
            if (lv.LoanRequest != null)
                lv.LoanRequest.Status = "BackgroundVerified";

            _uow.LoanVerifications.Remove(lv);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Loan verification deleted.");
        }

        // ---------- Help Reports ----------
        public async Task<ServiceResult<List<HelpReportDto>>> GetHelpReportsAsync()
        {
            var reports = await _uow.HelpReports.GetAllDetailedAsync();
            var dtos = reports.Select(h => new HelpReportDto
            {
                Id = h.Id,
                RaisedBy = h.Customer != null ? h.Customer.User!.FullName : h.Officer!.User!.FullName,
                RaisedByRole = h.Customer != null ? "Customer" : "Officer",
                Subject = h.Subject,
                Message = h.Message,
                Status = h.Status,
                AdminResponse = h.AdminResponse,
                CreatedAt = h.CreatedAt,
                UpdatedAt = h.UpdatedAt
            }).ToList();

            return ServiceResult<List<HelpReportDto>>.Ok(dtos);
        }

        public async Task<ServiceResult> UpdateHelpReportAsync(int id, UpdateHelpReportDto dto)
        {
            var h = await _uow.HelpReports.GetByIdAsync(id);
            if (h == null) return ServiceResult.NotFound("Help report not found.");

            h.Status = dto.Status;
            h.AdminResponse = dto.AdminResponse;
            h.UpdatedAt = DateTime.UtcNow;

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Help report updated.");
        }

        // ---------- Feedback Questions ----------
        public async Task<ServiceResult<List<FeedbackQuestionDto>>> GetFeedbackQuestionsAsync()
        {
            var questions = await _uow.FeedbackQuestions.GetAllAsync();
            var dtos = questions.Select(q => new FeedbackQuestionDto
            {
                Id = q.Id,
                Question = q.Question,
                Active = q.Active
            }).ToList();

            return ServiceResult<List<FeedbackQuestionDto>>.Ok(dtos);
        }

        public async Task<ServiceResult<FeedbackQuestionDto>> CreateFeedbackQuestionAsync(CreateFeedbackQuestionDto dto)
        {
            var question = new FeedbackQuestion { Question = dto.Question, Active = true };
            await _uow.FeedbackQuestions.AddAsync(question);
            await _uow.SaveChangesAsync();

            var result = new FeedbackQuestionDto { Id = question.Id, Question = question.Question, Active = question.Active };
            return ServiceResult<FeedbackQuestionDto>.Created(result, "Feedback question added.");
        }

        public async Task<ServiceResult> UpdateFeedbackQuestionAsync(int id, FeedbackQuestionDto dto)
        {
            var question = await _uow.FeedbackQuestions.GetByIdAsync(id);
            if (question == null) return ServiceResult.NotFound("Feedback question not found.");

            question.Question = dto.Question;
            question.Active = dto.Active;

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Feedback question updated.");
        }

        // ---------- Customer Feedback (view only) ----------
        public async Task<ServiceResult<List<CustomerFeedbackDto>>> GetCustomerFeedbackAsync()
        {
            var feedback = await _uow.CustomerFeedbacks.GetAllDetailedAsync();
            var dtos = feedback.Select(cf => new CustomerFeedbackDto
            {
                Id = cf.Id,
                CustomerName = cf.Customer!.User!.FullName,
                Question = cf.FeedbackQuestion!.Question,
                Answer = cf.Answer,
                CreatedAt = cf.CreatedAt
            }).ToList();

            return ServiceResult<List<CustomerFeedbackDto>>.Ok(dtos);
        }

        // ---------- Loan Types ----------
        public async Task<ServiceResult<List<LoanTypeDto>>> GetLoanTypesAsync()
        {
            var types = await _uow.LoanTypes.GetAllAsync();
            var dtos = types.Select(MapToLoanTypeDto).ToList();
            return ServiceResult<List<LoanTypeDto>>.Ok(dtos);
        }

        // ---------- Private mapping helpers ----------
        private static UserListItemDto MapToUserListItem(Customer c) => new()
        {
            Id = c.Id,
            UserId = c.UserId,
            FullName = c.User!.FullName,
            Email = c.User.Email,
            Phone = c.User.Phone,
            Status = c.User.Status,
            CreatedAt = c.User.CreatedAt
        };

        private static LoanRequestDto MapToLoanRequestDto(LoanRequest lr) => new()
        {
            Id = lr.Id,
            CustomerName = lr.Customer!.User!.FullName,
            CustomerEmail = lr.Customer.User.Email,
            LoanTypeName = lr.LoanType!.Name,
            Amount = lr.Amount,
            TenureMonths = lr.TenureMonths,
            Purpose = lr.Purpose,
            Status = lr.Status,
            AssignedOfficerId = lr.AssignedOfficerId,
            AssignedOfficerName = lr.AssignedOfficer != null ? lr.AssignedOfficer.User!.FullName : null,
            CreatedAt = lr.CreatedAt
        };

        private static LoanTypeDto MapToLoanTypeDto(LoanType lt) => new()
        {
            Id = lt.Id,
            Name = lt.Name,
            Description = lt.Description,
            InterestRate = lt.InterestRate,
            MaxTenureMonths = lt.MaxTenureMonths
        };
    }
}
