namespace LoanManagement.API.DTOs
{
    public class UserListItemDto
    {
        public int Id { get; set; } // Customer.Id or LoanOfficer.Id
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class ApproveRejectDto
    {
        // "Approved" or "Rejected"
        public string Status { get; set; } = string.Empty;
    }

    public class AssignOfficerDto
    {
        public int OfficerId { get; set; }
    }

    public class LoanRequestDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string LoanTypeName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int TenureMonths { get; set; }
        public string? Purpose { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? AssignedOfficerId { get; set; }
        public string? AssignedOfficerName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class VerificationDto
    {
        public int Id { get; set; }
        public int LoanRequestId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string LoanTypeName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string OfficerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class UpdateVerificationDto
    {
        public string Status { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }

    public class FeedbackQuestionDto
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public bool Active { get; set; }
    }

    public class CreateFeedbackQuestionDto
    {
        public string Question { get; set; } = string.Empty;
    }

    public class CustomerFeedbackDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class HelpReportDto
    {
        public int Id { get; set; }
        public string RaisedBy { get; set; } = string.Empty;
        public string RaisedByRole { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AdminResponse { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class UpdateHelpReportDto
    {
        public string Status { get; set; } = string.Empty;
        public string? AdminResponse { get; set; }
    }

    public class CreateHelpReportDto
    {
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class LoanTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal InterestRate { get; set; }
        public int MaxTenureMonths { get; set; }
    }

    public class DashboardStatsDto
    {
        public int TotalCustomers { get; set; }
        public int PendingCustomers { get; set; }
        public int TotalOfficers { get; set; }
        public int PendingOfficers { get; set; }
        public int TotalLoanRequests { get; set; }
        public int PendingLoanRequests { get; set; }
        public int OpenHelpReports { get; set; }
    }
}
