using GitQuest.Application.Xp.Commands.AwardXp;

namespace GitQuest.Application.Tests.Xp;

public sealed class AwardXpCommandHandlerTests
{
    [Fact]
    public async Task Handle_records_xp_log()
    {
        await using var dbContext = TestServices.CreateDbContext();
        var mapper = TestServices.CreateMapper();
        var userId = Guid.NewGuid();
        var handler = new AwardXpCommandHandler(dbContext, mapper);

        var result = await handler.Handle(
            new AwardXpCommand(userId, 100, " Manual Award "),
            CancellationToken.None);

        Assert.Equal(userId, result.UserId);
        Assert.Equal(100, result.Amount);
        Assert.Equal("Manual Award", result.Source);
        Assert.Single(dbContext.XpLogs);
    }

    [Fact]
    public async Task Handle_rejects_non_positive_amount()
    {
        await using var dbContext = TestServices.CreateDbContext();
        var mapper = TestServices.CreateMapper();
        var handler = new AwardXpCommandHandler(dbContext, mapper);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            handler.Handle(new AwardXpCommand(Guid.NewGuid(), 0, "Manual Award"), CancellationToken.None));
    }
}
