using AutoMapper;
using GitQuest.Application.Progress.Dtos;
using GitQuest.Application.Skills.Dtos;
using GitQuest.Application.Xp.Dtos;
using GitQuest.Domain.Entities;

namespace GitQuest.Application.Common.Mappings;

public sealed class SkillMappingProfile : Profile
{
    public SkillMappingProfile()
    {
        CreateMap<SkillNode, SkillNodeDto>()
            .ForCtorParam(
                nameof(SkillNodeDto.PrerequisiteSkillIds),
                options => options.MapFrom(skill => skill.Prerequisites
                    .Select(dependency => dependency.ParentSkillId)
                    .ToArray()));

        CreateMap<UserSkillProgress, UserSkillProgressDto>();
        CreateMap<XpLog, XpLogDto>();
    }
}
