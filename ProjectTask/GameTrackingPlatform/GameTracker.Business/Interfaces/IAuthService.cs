using GameTracker.Common.DTOs;

namespace GameTracker.Business.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileDto updateDto);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }
}
