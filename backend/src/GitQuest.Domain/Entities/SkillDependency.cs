namespace GitQuest.Domain.Entities;

public sealed class SkillDependency
{
    public Guid ParentSkillId { get; set; }

    public SkillNode ParentSkill { get; set; } = null!;

    public Guid ChildSkillId { get; set; }

    public SkillNode ChildSkill { get; set; } = null!;
}
