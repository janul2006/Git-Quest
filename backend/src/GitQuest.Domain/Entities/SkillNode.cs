namespace GitQuest.Domain.Entities;

public sealed class SkillNode
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int XpReward { get; set; }

    public bool IsActive { get; set; }

    public ICollection<SkillDependency> Prerequisites { get; set; } = new List<SkillDependency>();

    public ICollection<SkillDependency> Unlocks { get; set; } = new List<SkillDependency>();

    public ICollection<UserSkillProgress> UserProgress { get; set; } = new List<UserSkillProgress>();
}
