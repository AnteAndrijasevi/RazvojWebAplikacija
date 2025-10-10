using GameTracker.Common.DTOs;

namespace GameTracker.Business.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(UserDto user);
        int? GetUserIdFromToken(string token);
        bool ValidateToken(string token);

        string? GetUserRoleFromToken(string token);

    }
}
