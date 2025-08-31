using BankingAPI.Application.DTOs.Auth;

namespace BankingAPI.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<bool> LogoutAsync(string token);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
    }
}