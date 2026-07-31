using LoanManagement.API.Common;
using LoanManagement.API.DTOs;

namespace LoanManagement.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResult> RegisterAsync(RegisterDto dto);
        Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<ServiceResult<ProfileDto>> GetProfileAsync(int userId);
        Task<ServiceResult> UpdateProfileAsync(int userId, UpdateProfileDto dto);
        Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordDto dto);
    }
}
