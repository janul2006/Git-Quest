using GitQuest.Application.Progress.Queries.GetUserProgress;
using GitQuest.Domain.Entities;

namespace GitQuest.Application.Tests.Progress;

public sealed class GetUserProgressQueryHandlerTests
{
    [Fact]
    public async Task Handle_returns_progress_for_requested_user()
    {
        await using var dbContext = TestServices.CreateDbContext();
        var mapper = TestServices.CreateMapper();
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var skillId = Guid.NewGuid();

        dbContext.SkillNodes.Add(new SkillNode
        {
            Id = skillId,
            Name = "Git Basics",
            Description = "Learn repository basics.",
            Category = "Git",
            XpReward = 50,
            IsActive = true
        });
        dbContext.UserSkillProgress.AddRange(
            new UserSkillProgress
            {
                UserId = userId,
                SkillId = skillId,
                IsUnlocked = true,
                UnlockedAt = DateTimeOffset.UtcNow
            },
            new UserSkillProgress
            {
                UserId = otherUserId,
                SkillId = skillId,
                IsUnlocked = false
            });
        await dbContext.SaveChangesAsync();

        var handler = new GetUserProgressQueryHandler(dbContext, mapper);

        var result = await handler.Handle(new GetUserProgressQuery(userId), CancellationToken.None);

        var progress = Assert.Single(result);
        Assert.Equal(userId, progress.UserId);
        Assert.Equal(skillId, progress.SkillId);
        Assert.True(progress.IsUnlocked);
        Assert.Equal("Git Basics", progress.Skill.Name);
    }
}
