using BankingAPI.Application.DTOs.Auth;
using BankingAPI.Application.DTOs.User;

namespace BankingAPI.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetProfileAsync(Guid userId);
        Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileDto updateProfileDto);
    }
}