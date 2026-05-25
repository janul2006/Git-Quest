namespace GitQuest.Application.Skills.Validation;

public sealed record SkillDependencyEdge(Guid ParentSkillId, Guid ChildSkillId);
