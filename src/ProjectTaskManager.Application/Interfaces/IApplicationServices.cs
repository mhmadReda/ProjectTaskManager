using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string role, string firstName, string lastName);
}

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}
