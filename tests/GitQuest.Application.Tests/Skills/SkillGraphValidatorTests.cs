using GitQuest.Application.Skills.Validation;

namespace GitQuest.Application.Tests.Skills;

public sealed class SkillGraphValidatorTests
{
    [Fact]
    public void EnsureAcyclic_allows_acyclic_graph()
    {
        var validator = new SkillGraphValidator();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var third = Guid.NewGuid();

        validator.EnsureAcyclic(
        [
            new SkillDependencyEdge(first, second),
            new SkillDependencyEdge(second, third)
        ]);
    }

    [Fact]
    public void EnsureAcyclic_rejects_cycle()
    {
        var validator = new SkillGraphValidator();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() =>
            validator.EnsureAcyclic(
            [
                new SkillDependencyEdge(first, second),
                new SkillDependencyEdge(second, first)
            ]));
    }
}
