namespace FitLifeFrontend.Models;

public record Membership(
    string MemberId,
    MembershipStatus Status,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsActive);

public record Member(
    string Id,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? HomeCenter,
    Membership Membership,
    DateTimeOffset CreatedAt)
{
    public string FullName => $"{FirstName} {LastName}".Trim();
}

public record CreateMemberRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? HomeCenter);

public record UpdateMemberRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? HomeCenter);

public record UpdateMembershipStatusRequest(
    MembershipStatus Status);