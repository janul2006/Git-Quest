using AutoMapper;
using AutoMapper.QueryableExtensions;
using GitQuest.Application.Common.Interfaces;
using GitQuest.Application.Progress.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GitQuest.Application.Progress.Queries.GetUserProgress;

public sealed class GetUserProgressQueryHandler(
    IApplicationDbContext dbContext,
    IMapper mapper) : IRequestHandler<GetUserProgressQuery, IReadOnlyCollection<UserSkillProgressDto>>
{
    public async Task<IReadOnlyCollection<UserSkillProgressDto>> Handle(
        GetUserProgressQuery request,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserSkillProgress
            .AsNoTracking()
            .Where(progress => progress.UserId == request.UserId)
            .OrderBy(progress => progress.Skill.Category)
            .ThenBy(progress => progress.Skill.Name)
            .ProjectTo<UserSkillProgressDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
