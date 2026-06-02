using GitQuest.Application.Skills.Queries.GetSkillTree;
using GitQuest.Domain.Entities;

namespace GitQuest.Application.Tests.Skills;

public sealed class GetSkillTreeQueryHandlerTests
{
    [Fact]
    public async Task Handle_returns_active_skills_with_prerequisites()
    {
        await using var dbContext = TestServices.CreateDbContext();
        var mapper = TestServices.CreateMapper();
        var basicsId = Guid.NewGuid();
        var branchingId = Guid.NewGuid();

        dbContext.SkillNodes.AddRange(
            new SkillNode
            {
                Id = basicsId,
                Name = "Git Basics",
                Description = "Learn repository basics.",
                Category = "Git",
                XpReward = 50,
                IsActive = true
            },
            new SkillNode
            {
                Id = branchingId,
                Name = "Branching",
                Description = "Work with branches.",
                Category = "Git",
                XpReward = 75,
                IsActive = true
            },
            new SkillNode
            {
                Id = Guid.NewGuid(),
                Name = "Inactive Skill",
                Description = "Hidden from the active tree.",
                Category = "Git",
                XpReward = 25,
                IsActive = false
            });
        await dbContext.SaveChangesAsync();

        dbContext.SkillDependencies.Add(new SkillDependency
        {
            ParentSkillId = basicsId,
            ChildSkillId = branchingId
        });
        await dbContext.SaveChangesAsync();

        var handler = new GetSkillTreeQueryHandler(dbContext, mapper);

        var result = await handler.Handle(new GetSkillTreeQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count);
        var branching = Assert.Single(result, skill => skill.Id == branchingId);
        Assert.Contains(basicsId, branching.PrerequisiteSkillIds);
    }
}
