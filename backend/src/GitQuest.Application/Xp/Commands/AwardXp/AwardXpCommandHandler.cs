using AutoMapper;
using GitQuest.Application.Common.Interfaces;
using GitQuest.Application.Xp.Dtos;
using GitQuest.Domain.Entities;
using MediatR;

namespace GitQuest.Application.Xp.Commands.AwardXp;

public sealed class AwardXpCommandHandler(
    IApplicationDbContext dbContext,
    IMapper mapper) : IRequestHandler<AwardXpCommand, XpLogDto>
{
    public async Task<XpLogDto> Handle(
        AwardXpCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Amount), "XP amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Source))
        {
            throw new ArgumentException("XP source is required.", nameof(request.Source));
        }

        var xpLog = new XpLog
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Amount = request.Amount,
            Source = request.Source.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        dbContext.XpLogs.Add(xpLog);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<XpLogDto>(xpLog);
    }
}
