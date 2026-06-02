using GitQuest.Application.Skills.Dtos;
using MediatR;

namespace GitQuest.Application.Skills.Queries.GetSkillTree;

/// <summary>
/// Retrieves the active skill graph used by the client skill tree.
/// </summary>
public sealed record GetSkillTreeQuery : IRequest<IReadOnlyCollection<SkillNodeDto>>;
