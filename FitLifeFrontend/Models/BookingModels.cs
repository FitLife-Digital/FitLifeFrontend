namespace FitLifeFrontend.Models;

public record CreateBookingRequest(string ClassId);

public record Booking(
    string Id,
    string MemberId,
    string ClassId,
    string? ClassName,
    DateTimeOffset? ClassStart,
    BookingStatus Status,
    CancellationReason? CancellationReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CancelledAt);

public record Availability(
    string ClassId,
    int Capacity,
    int BookedCount,
    int AvailableSpots);