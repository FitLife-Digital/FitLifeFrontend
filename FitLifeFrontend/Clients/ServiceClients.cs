using System.Net.Http.Json;
using FitLifeFrontend.Models;

namespace FitLifeFrontend.Clients;

public interface IAuthClient
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<User> GetMeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetUsersAsync(CancellationToken ct = default);
    Task<User> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default);
    Task DeleteUserAsync(string userId, CancellationToken ct = default);
}

public class AuthClient(HttpClient httpClient) : ServiceClientBase(httpClient), IAuthClient
{
    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var response = await Http.PostAsJsonAsync("api/auth/login", request, JsonOptions, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<TokenResponse>(JsonOptions, ct))!;
    }

    public async Task<User> GetMeAsync(CancellationToken ct = default)
    {
        var response = await Http.GetAsync("api/auth/me", ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<User>(JsonOptions, ct))!;
    }

    public async Task<IReadOnlyList<User>> GetUsersAsync(CancellationToken ct = default)
    {
        var response = await Http.GetAsync("api/auth/users", ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<User>>(JsonOptions, ct) ?? [];
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var response = await Http.PostAsJsonAsync("api/auth/users", request, JsonOptions, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<User>(JsonOptions, ct))!;
    }

    public async Task DeleteUserAsync(string userId, CancellationToken ct = default)
    {
        var response = await Http.DeleteAsync($"api/auth/users/{Uri.EscapeDataString(userId)}", ct);
        await EnsureSuccessAsync(response, ct);
    }
}

public interface IMemberClient
{
    Task<Member> GetMyMemberAsync(CancellationToken ct = default);
    Task<Member> GetMemberAsync(string memberId, CancellationToken ct = default);
    Task<Membership> GetMembershipAsync(string memberId, CancellationToken ct = default);
    Task<IReadOnlyList<Member>> GetMembersAsync(CancellationToken ct = default);
    Task<Member> CreateMemberAsync(CreateMemberRequest request, CancellationToken ct = default);
    Task<Member> UpdateMemberAsync(string memberId, UpdateMemberRequest request, CancellationToken ct = default);
    Task<Membership> UpdateMembershipStatusAsync(string memberId, MembershipStatus status, CancellationToken ct = default);
    Task DeleteMemberAsync(string memberId, CancellationToken ct = default);
}

public class MemberClient(HttpClient httpClient) : ServiceClientBase(httpClient), IMemberClient
{
    public async Task<Member> GetMyMemberAsync(CancellationToken ct = default)
    {
        var response = await Http.GetAsync("api/members/me", ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Member>(JsonOptions, ct))!;
    }

    public async Task<Member> GetMemberAsync(string memberId, CancellationToken ct = default)
    {
        var response = await Http.GetAsync($"api/members/{Uri.EscapeDataString(memberId)}", ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Member>(JsonOptions, ct))!;
    }

    public async Task<Membership> GetMembershipAsync(string memberId, CancellationToken ct = default)
    {
        var response = await Http.GetAsync($"api/members/{Uri.EscapeDataString(memberId)}/membership", ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Membership>(JsonOptions, ct))!;
    }

    public async Task<IReadOnlyList<Member>> GetMembersAsync(CancellationToken ct = default)
    {
        var response = await Http.GetAsync("api/members", ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<Member>>(JsonOptions, ct) ?? [];
    }

    public async Task<Member> CreateMemberAsync(CreateMemberRequest request, CancellationToken ct = default)
    {
        var response = await Http.PostAsJsonAsync("api/members", request, JsonOptions, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Member>(JsonOptions, ct))!;
    }

    public async Task<Member> UpdateMemberAsync(string memberId, UpdateMemberRequest request, CancellationToken ct = default)
    {
        var response = await Http.PutAsJsonAsync($"api/members/{Uri.EscapeDataString(memberId)}", request, JsonOptions, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Member>(JsonOptions, ct))!;
    }

    public async Task<Membership> UpdateMembershipStatusAsync(string memberId, MembershipStatus status, CancellationToken ct = default)
    {
        var response = await Http.PatchAsJsonAsync(
            $"api/members/{Uri.EscapeDataString(memberId)}/membership",
            new UpdateMembershipStatusRequest(status),
            JsonOptions,
            ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Membership>(JsonOptions, ct))!;
    }

    public async Task DeleteMemberAsync(string memberId, CancellationToken ct = default)
    {
        var response = await Http.DeleteAsync($"api/members/{Uri.EscapeDataString(memberId)}", ct);
        await EnsureSuccessAsync(response, ct);
    }
}

public interface IClassClient
{
    Task<IReadOnlyList<FitnessClass>> GetClassesAsync(
        string? center = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken ct = default);

    Task<FitnessClass> GetClassAsync(string classId, CancellationToken ct = default);
    Task<FitnessClass> CreateClassAsync(CreateClassRequest request, CancellationToken ct = default);
    Task DeleteClassAsync(string classId, CancellationToken ct = default);
}

public class ClassClient(HttpClient httpClient) : ServiceClientBase(httpClient), IClassClient
{
    public async Task<IReadOnlyList<FitnessClass>> GetClassesAsync(
        string? center = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken ct = default)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrWhiteSpace(center))
            queryParams.Add($"center={Uri.EscapeDataString(center)}");
        if (from.HasValue)
            queryParams.Add($"from={Uri.EscapeDataString(from.Value.ToString("O"))}");
        if (to.HasValue)
            queryParams.Add($"to={Uri.EscapeDataString(to.Value.ToString("O"))}");

        var url = queryParams.Count > 0
            ? $"api/classes?{string.Join("&", queryParams)}"
            : "api/classes";

        var response = await Http.GetAsync(url, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<FitnessClass>>(JsonOptions, ct) ?? [];
    }

    public async Task<FitnessClass> GetClassAsync(string classId, CancellationToken ct = default)
    {
        var response = await Http.GetAsync($"api/classes/{Uri.EscapeDataString(classId)}", ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FitnessClass>(JsonOptions, ct))!;
    }

    public async Task<FitnessClass> CreateClassAsync(CreateClassRequest request, CancellationToken ct = default)
    {
        var response = await Http.PostAsJsonAsync("api/classes", request, JsonOptions, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FitnessClass>(JsonOptions, ct))!;
    }

    public async Task DeleteClassAsync(string classId, CancellationToken ct = default)
    {
        var response = await Http.DeleteAsync($"api/classes/{Uri.EscapeDataString(classId)}", ct);
        await EnsureSuccessAsync(response, ct);
    }
}

public interface IBookingClient
{
    Task<Availability> GetAvailabilityAsync(string classId, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetMyBookingsAsync(BookingStatus? status = null, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetBookingsForClassAsync(string classId, BookingStatus? status = null, CancellationToken ct = default);
    Task<Booking> CreateBookingAsync(string classId, CancellationToken ct = default);
    Task<Booking> CancelBookingAsync(string bookingId, CancellationToken ct = default);
}

public class BookingClient(HttpClient httpClient) : ServiceClientBase(httpClient), IBookingClient
{
    public async Task<Availability> GetAvailabilityAsync(string classId, CancellationToken ct = default)
    {
        var response = await Http.GetAsync($"api/bookings/classes/{Uri.EscapeDataString(classId)}/availability", ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Availability>(JsonOptions, ct))!;
    }

    public async Task<IReadOnlyList<Booking>> GetMyBookingsAsync(BookingStatus? status = null, CancellationToken ct = default)
    {
        var url = status.HasValue
            ? $"api/bookings/me?status={status.Value}"
            : "api/bookings/me";

        var response = await Http.GetAsync(url, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<Booking>>(JsonOptions, ct) ?? [];
    }

    public async Task<IReadOnlyList<Booking>> GetBookingsForClassAsync(string classId, BookingStatus? status = null, CancellationToken ct = default)
    {
        var url = status.HasValue
            ? $"api/bookings?classId={Uri.EscapeDataString(classId)}&status={status.Value}"
            : $"api/bookings?classId={Uri.EscapeDataString(classId)}";

        var response = await Http.GetAsync(url, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<Booking>>(JsonOptions, ct) ?? [];
    }

    public async Task<Booking> CreateBookingAsync(string classId, CancellationToken ct = default)
    {
        var response = await Http.PostAsJsonAsync("api/bookings", new CreateBookingRequest(classId), JsonOptions, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Booking>(JsonOptions, ct))!;
    }

    public async Task<Booking> CancelBookingAsync(string bookingId, CancellationToken ct = default)
    {
        var response = await Http.PostAsync($"api/bookings/{Uri.EscapeDataString(bookingId)}/cancel", null, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Booking>(JsonOptions, ct))!;
    }
}
