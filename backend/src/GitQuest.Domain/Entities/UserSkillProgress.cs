namespace GitQuest.Domain.Entities;

public sealed class UserSkillProgress
{
    public Guid UserId { get; set; }

    public Guid SkillId { get; set; }

    public SkillNode Skill { get; set; } = null!;

    public bool IsUnlocked { get; set; }

    public DateTimeOffset? UnlockedAt { get; set; }
}
