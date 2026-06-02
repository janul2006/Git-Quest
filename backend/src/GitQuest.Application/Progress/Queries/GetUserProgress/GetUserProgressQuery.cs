using GitQuest.Application.Progress.Dtos;
using MediatR;

namespace GitQuest.Application.Progress.Queries.GetUserProgress;

/// <summary>
/// Retrieves recorded skill progress for a user.
/// </summary>
public sealed record GetUserProgressQuery(Guid UserId) : IRequest<IReadOnlyCollection<UserSkillProgressDto>>;
