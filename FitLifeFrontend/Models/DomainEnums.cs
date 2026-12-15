namespace FitLifeFrontend.Models;

public enum Role
{
    Member,
    Trainer,
    Admin
}

public enum MembershipStatus
{
    Active,
    Paused,
    Cancelled
}

public enum BookingStatus
{
    Active,
    Cancelled
}

public enum CancellationReason
{
    MemberCancelled,
    AdminCancelled,
    MemberDeleted
}