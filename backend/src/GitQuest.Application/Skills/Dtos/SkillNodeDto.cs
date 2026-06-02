namespace GitQuest.Application.Skills.Dtos;

/// <summary>
/// Represents a skill node and its prerequisite links in the skill tree.
/// </summary>
public sealed record SkillNodeDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    int XpReward,
    bool IsActive,
    IReadOnlyCollection<Guid> PrerequisiteSkillIds);
