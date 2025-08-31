using Microsoft.EntityFrameworkCore;
using BankingAPI.Application.DTOs.Auth;
using BankingAPI.Application.DTOs.User;
using BankingAPI.Application.Interfaces;
using BankingAPI.Infrastructure.Data;

namespace BankingAPI.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly BankingDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(BankingDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<UserDto> GetProfileAsync(Guid userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    throw new InvalidOperationException("User not found");
                }

                return new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address,
                    DateOfBirth = user.DateOfBirth,
                    IsEmailVerified = user.IsEmailVerified,
                    IsTwoFactorEnabled = user.IsTwoFactorEnabled,
                    Role = user.Role.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile: {UserId}", userId);
                throw;
            }
        }

        public async Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileDto updateProfileDto)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    throw new InvalidOperationException("User not found");
                }

                user.FirstName = updateProfileDto.FirstName;
                user.LastName = updateProfileDto.LastName;
                user.PhoneNumber = updateProfileDto.PhoneNumber;
                user.Address = updateProfileDto.Address;
                user.DateOfBirth = updateProfileDto.DateOfBirth;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("User profile updated: {UserId}", userId);

                return new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address,
                    DateOfBirth = user.DateOfBirth,
                    IsEmailVerified = user.IsEmailVerified,
                    IsTwoFactorEnabled = user.IsTwoFactorEnabled,
                    Role = user.Role.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile: {UserId}", userId);
                throw;
            }
        }
    }
}