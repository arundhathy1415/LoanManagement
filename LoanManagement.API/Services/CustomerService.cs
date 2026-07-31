using LoanManagement.API.Common;
using LoanManagement.API.DTOs;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using LoanManagement.API.Services.Interfaces;

namespace LoanManagement.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _uow;

        public CustomerService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        private async Task<Customer?> GetCurrentCustomerAsync(int userId)
            => await _uow.Customers.GetByUserIdAsync(userId);

        public async Task<ServiceResult<List<LoanTypeDto>>> GetLoanTypesAsync()
        {
            var types = await _uow.LoanTypes.GetAllAsync();
            var dtos = types.Select(lt => new LoanTypeDto
            {
                Id = lt.Id,
                Name = lt.Name,
                Description = lt.Description,
                InterestRate = lt.InterestRate,
                MaxTenureMonths = lt.MaxTenureMonths
            }).ToList();

            return ServiceResult<List<LoanTypeDto>>.Ok(dtos);
        }

        public async Task<ServiceResult<int>> ApplyLoanAsync(int userId, ApplyLoanDto dto)
        {
            var customer = await GetCurrentCustomerAsync(userId);
            if (customer == null) return ServiceResult<int>.NotFound("Customer profile not found.");

            var loanType = await _uow.LoanTypes.GetByIdAsync(dto.LoanTypeId);
            if (loanType == null) return ServiceResult<int>.BadRequest("Invalid loan type.");

            if (dto.Amount <= 0) return ServiceResult<int>.BadRequest("Amount must be greater than zero.");

            if (dto.TenureMonths <= 0 || dto.TenureMonths > loanType.MaxTenureMonths)
                return ServiceResult<int>.BadRequest($"Tenure must be between 1 and {loanType.MaxTenureMonths} months for this loan type.");

            var loanRequest = new LoanRequest
            {
                CustomerId = customer.Id,
                LoanTypeId = dto.LoanTypeId,
                Amount = dto.Amount,
                TenureMonths = dto.TenureMonths,
                Purpose = dto.Purpose,
                Status = "Pending"
            };

            await _uow.LoanRequests.AddAsync(loanRequest);
            await _uow.SaveChangesAsync();

            return ServiceResult<int>.Created(loanRequest.Id, "Loan request submitted successfully.");
        }

        public async Task<ServiceResult<List<LoanRequestDto>>> GetMyLoanRequestsAsync(int userId)
        {
            var customer = await GetCurrentCustomerAsync(userId);
            if (customer == null) return ServiceResult<List<LoanRequestDto>>.NotFound("Customer profile not found.");

            var requests = await _uow.LoanRequests.GetByCustomerIdDetailedAsync(customer.Id);
            var dtos = requests.Select(lr => new LoanRequestDto
            {
                Id = lr.Id,
                CustomerName = string.Empty,
                CustomerEmail = string.Empty,
                LoanTypeName = lr.LoanType!.Name,
                Amount = lr.Amount,
                TenureMonths = lr.TenureMonths,
                Purpose = lr.Purpose,
                Status = lr.Status,
                AssignedOfficerId = lr.AssignedOfficerId,
                AssignedOfficerName = lr.AssignedOfficer != null ? lr.AssignedOfficer.User!.FullName : null,
                CreatedAt = lr.CreatedAt
            }).ToList();

            return ServiceResult<List<LoanRequestDto>>.Ok(dtos);
        }

        public async Task<ServiceResult<List<HelpReportDto>>> GetMyHelpReportsAsync(int userId)
        {
            var customer = await GetCurrentCustomerAsync(userId);
            if (customer == null) return ServiceResult<List<HelpReportDto>>.NotFound("Customer profile not found.");

            var reports = await _uow.HelpReports.GetByCustomerIdAsync(customer.Id);
            var dtos = reports.Select(h => new HelpReportDto
            {
                Id = h.Id,
                RaisedBy = string.Empty,
                RaisedByRole = "Customer",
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
            var customer = await GetCurrentCustomerAsync(userId);
            if (customer == null) return ServiceResult<int>.NotFound("Customer profile not found.");

            var help = new HelpReport
            {
                CustomerId = customer.Id,
                Subject = dto.Subject,
                Message = dto.Message,
                Status = "Open"
            };

            await _uow.HelpReports.AddAsync(help);
            await _uow.SaveChangesAsync();

            return ServiceResult<int>.Created(help.Id, "Help request submitted.");
        }

        public async Task<ServiceResult<List<FeedbackQuestionDto>>> GetActiveFeedbackQuestionsAsync()
        {
            var questions = await _uow.FeedbackQuestions.GetActiveAsync();
            var dtos = questions.Select(q => new FeedbackQuestionDto
            {
                Id = q.Id,
                Question = q.Question,
                Active = q.Active
            }).ToList();

            return ServiceResult<List<FeedbackQuestionDto>>.Ok(dtos);
        }

        public async Task<ServiceResult> SubmitFeedbackAsync(int userId, SubmitFeedbackDto dto)
        {
            var customer = await GetCurrentCustomerAsync(userId);
            if (customer == null) return ServiceResult.NotFound("Customer profile not found.");

            var question = await _uow.FeedbackQuestions.GetByIdAsync(dto.FeedbackQuestionId);
            if (question == null) return ServiceResult.BadRequest("Invalid feedback question.");

            await _uow.CustomerFeedbacks.AddAsync(new CustomerFeedback
            {
                CustomerId = customer.Id,
                FeedbackQuestionId = dto.FeedbackQuestionId,
                Answer = dto.Answer
            });
            await _uow.SaveChangesAsync();

            return ServiceResult.Ok("Feedback submitted. Thank you!");
        }
    }
}
