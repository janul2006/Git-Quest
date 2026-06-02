using AutoMapper;
using AutoMapper.QueryableExtensions;
using GitQuest.Application.Common.Interfaces;
using GitQuest.Application.Skills.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GitQuest.Application.Skills.Queries.GetSkillTree;

public sealed class GetSkillTreeQueryHandler(
    IApplicationDbContext dbContext,
    IMapper mapper) : IRequestHandler<GetSkillTreeQuery, IReadOnlyCollection<SkillNodeDto>>
{
    public async Task<IReadOnlyCollection<SkillNodeDto>> Handle(
        GetSkillTreeQuery request,
        CancellationToken cancellationToken)
    {
        return await dbContext.SkillNodes
            .AsNoTracking()
            .Where(skill => skill.IsActive)
            .OrderBy(skill => skill.Category)
            .ThenBy(skill => skill.Name)
            .ProjectTo<SkillNodeDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
