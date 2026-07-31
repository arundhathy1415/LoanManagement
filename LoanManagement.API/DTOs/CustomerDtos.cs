namespace LoanManagement.API.DTOs
{
    public class ApplyLoanDto
    {
        public int LoanTypeId { get; set; }
        public decimal Amount { get; set; }
        public int TenureMonths { get; set; }
        public string? Purpose { get; set; }
    }

    public class SubmitFeedbackDto
    {
        public int FeedbackQuestionId { get; set; }
        public string Answer { get; set; } = string.Empty;
    }
}
