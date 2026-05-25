namespace GitQuest.Application.Skills.Validation;

public interface ISkillGraphValidator
{
    void EnsureAcyclic(IEnumerable<SkillDependencyEdge> dependencies);
}
