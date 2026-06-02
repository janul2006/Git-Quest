using GitQuest.Application.Xp.Dtos;
using MediatR;

namespace GitQuest.Application.Xp.Commands.AwardXp;

/// <summary>
/// Records an XP award for a user.
/// </summary>
public sealed record AwardXpCommand(
    Guid UserId,
    int Amount,
    string Source) : IRequest<XpLogDto>;
