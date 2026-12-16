namespace FitLifeFrontend.Models;

public record TimeSlot(
    DateTimeOffset Start,
    DateTimeOffset End);

public record FitnessClass(
    string Id,
    string Name,
    string? Description,
    string Center,
    string? Room,
    string? TrainerName,
    TimeSlot TimeSlot,
    int Capacity,
    bool HasStarted,
    DateTimeOffset CreatedAt);

public record CreateClassRequest(
    string Name,
    string? Description,
    string Center,
    string? Room,
    string? TrainerName,
    TimeSlot TimeSlot,
    int Capacity);