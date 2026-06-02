using GitQuest.Application.Skills.Dtos;

namespace GitQuest.Application.Progress.Dtos;

/// <summary>
/// Represents a user's unlock state for one skill.
/// </summary>
public sealed record UserSkillProgressDto(
    Guid UserId,
    Guid SkillId,
    bool IsUnlocked,
    DateTimeOffset? UnlockedAt,
    SkillNodeDto Skill);
