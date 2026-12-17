namespace FitLifeFrontend.Models;

public record LoginRequest(string Email, string Password);

public record TokenResponse(
    string AccessToken,
    string TokenType,
    int ExpiresIn);

public record CreateUserRequest(
    string Email,
    string Password,
    Role Role,
    string? MemberId = null);

public record User(
    string Id,
    string Email,
    Role Role,
    string? MemberId,
    DateTimeOffset CreatedAt);