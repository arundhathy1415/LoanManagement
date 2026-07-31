using LoanManagement.API.Common;
using LoanManagement.API.DTOs;
using LoanManagement.API.Models;
using LoanManagement.API.Repositories.Interfaces;
using LoanManagement.API.Services.Interfaces;

namespace LoanManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly ITokenService _tokenService;

        public AuthService(IUnitOfWork uow, ITokenService tokenService)
        {
            _uow = uow;
            _tokenService = tokenService;
        }

        public async Task<ServiceResult> RegisterAsync(RegisterDto dto)
        {
            if (dto.Role != "Customer" && dto.Role != "Officer")
                return ServiceResult.BadRequest("Role must be either 'Customer' or 'Officer'.");

            if (await _uow.Users.EmailExistsAsync(dto.Email))
                return ServiceResult.BadRequest("Email is already registered.");

            var role = await _uow.Roles.GetByNameAsync(dto.Role);
            if (role == null) return ServiceResult.BadRequest("Invalid role.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Phone = dto.Phone,
                Address = dto.Address,
                RoleId = role.Id,
                Status = "Pending"
            };

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();

            if (dto.Role == "Customer")
                await _uow.Customers.AddAsync(new Customer { UserId = user.Id });
            else
                await _uow.LoanOfficers.AddAsync(new LoanOfficer { UserId = user.Id });

            await _uow.SaveChangesAsync();

            return ServiceResult.Ok("Registration successful. Your account is pending Admin approval.");
        }

        public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _uow.Users.GetByEmailWithRoleAsync(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ServiceResult<AuthResponseDto>.Unauthorized("Invalid email or password.");

            if (user.Status == "Pending")
                return ServiceResult<AuthResponseDto>.Unauthorized("Your account is pending Admin approval.");

            if (user.Status == "Rejected")
                return ServiceResult<AuthResponseDto>.Unauthorized("Your account registration was rejected. Please contact Admin.");

            var token = _tokenService.GenerateToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role!.Name,
                Status = user.Status
            };

            return ServiceResult<AuthResponseDto>.Ok(response);
        }

        public async Task<ServiceResult<ProfileDto>> GetProfileAsync(int userId)
        {
            var user = await _uow.Users.GetByIdWithRoleAsync(userId);
            if (user == null) return ServiceResult<ProfileDto>.NotFound("User not found.");

            var profile = new ProfileDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Role!.Name,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };

            return ServiceResult<ProfileDto>.Ok(profile);
        }

        public async Task<ServiceResult> UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null) return ServiceResult.NotFound("User not found.");

            user.FullName = dto.FullName;
            user.Phone = dto.Phone;
            user.Address = dto.Address;

            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Profile updated successfully.");
        }

        public async Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null) return ServiceResult.NotFound("User not found.");

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                return ServiceResult.BadRequest("Current password is incorrect.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _uow.SaveChangesAsync();

            return ServiceResult.Ok("Password changed successfully.");
        }
    }
}
