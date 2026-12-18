using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class SkillsMapper
{
    public SkillEntity MapRequestDtoToEntity(SkillRequestDto requestDto)
    {
        return new SkillEntity()
        {
            SkillCategoryId = requestDto.SkillCategoryId,
            Name = requestDto.Name
        };
    }

    public SkillResponseDto MapEntityToResponseDto(SkillEntity entity)
    {
        return new SkillResponseDto()
        {
            SkillId = entity.SkillId,
            SkillCategoryId = entity.SkillCategoryId,
            Name = entity.Name,
            Position = entity.Position
        };
    }
}
