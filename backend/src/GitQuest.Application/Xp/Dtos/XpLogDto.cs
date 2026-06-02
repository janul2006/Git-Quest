namespace GitQuest.Application.Xp.Dtos;

/// <summary>
/// Represents a recorded XP award.
/// </summary>
public sealed record XpLogDto(
    Guid Id,
    Guid UserId,
    int Amount,
    string Source,
    DateTimeOffset CreatedAt);
