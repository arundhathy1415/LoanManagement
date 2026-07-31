namespace LoanManagement.API.DTOs
{
    public class AssignedRequestsDto
    {
        public List<VerificationDto> BackgroundVerifications { get; set; } = new();
        public List<VerificationDto> LoanVerifications { get; set; } = new();
    }
}
