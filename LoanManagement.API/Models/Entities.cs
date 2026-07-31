using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.API.Models
{
    public class Role
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = string.Empty;
        public ICollection<User> Users { get; set; } = new List<User>();
    }

    public class User
    {
        public int Id { get; set; }
        [Required] public string FullName { get; set; } = string.Empty;
        [Required] public string Email { get; set; } = string.Empty;
        [Required] public string PasswordHash { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public int RoleId { get; set; }
        public Role? Role { get; set; }

        // Pending, Approved, Rejected. Admin accounts are always Approved.
        public string Status { get; set; } = "Approved";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Customer? Customer { get; set; }
        public LoanOfficer? LoanOfficer { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<LoanRequest> LoanRequests { get; set; } = new List<LoanRequest>();
        public ICollection<CustomerFeedback> Feedbacks { get; set; } = new List<CustomerFeedback>();
        public ICollection<HelpReport> HelpReports { get; set; } = new List<HelpReport>();
    }

    public class LoanOfficer
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<BackgroundVerification> BackgroundVerifications { get; set; } = new List<BackgroundVerification>();
        public ICollection<LoanVerification> LoanVerifications { get; set; } = new List<LoanVerification>();
        public ICollection<HelpReport> HelpReports { get; set; } = new List<HelpReport>();
    }

    public class LoanType
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal InterestRate { get; set; }
        public int MaxTenureMonths { get; set; }
    }

    public class LoanRequest
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int LoanTypeId { get; set; }
        public LoanType? LoanType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public int TenureMonths { get; set; }
        public string? Purpose { get; set; }

        // Pending, OfficerAssigned, Approved, Rejected
        public string Status { get; set; } = "Pending";

        public int? AssignedOfficerId { get; set; }
        public LoanOfficer? AssignedOfficer { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public BackgroundVerification? BackgroundVerification { get; set; }
        public LoanVerification? LoanVerification { get; set; }
    }

    public class BackgroundVerification
    {
        public int Id { get; set; }
        public int LoanRequestId { get; set; }
        public LoanRequest? LoanRequest { get; set; }

        public int OfficerId { get; set; }
        public LoanOfficer? Officer { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Verified, Rejected
        public string? Remarks { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class LoanVerification
    {
        public int Id { get; set; }
        public int LoanRequestId { get; set; }
        public LoanRequest? LoanRequest { get; set; }

        public int OfficerId { get; set; }
        public LoanOfficer? Officer { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public string? Remarks { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class FeedbackQuestion
    {
        public int Id { get; set; }
        [Required] public string Question { get; set; } = string.Empty;
        public bool Active { get; set; } = true;
    }

    public class CustomerFeedback
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int FeedbackQuestionId { get; set; }
        public FeedbackQuestion? FeedbackQuestion { get; set; }

        [Required] public string Answer { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class HelpReport
    {
        public int Id { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? OfficerId { get; set; }
        public LoanOfficer? Officer { get; set; }

        [Required] public string Subject { get; set; } = string.Empty;
        [Required] public string Message { get; set; } = string.Empty;

        public string Status { get; set; } = "Open"; // Open, InProgress, Resolved
        public string? AdminResponse { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
