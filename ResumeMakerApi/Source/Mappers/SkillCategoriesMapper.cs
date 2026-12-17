using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class SkillCategoriesMapper
{
    public SkillCategoryEntity MapRequestDtoToEntity(SkillCategoryRequestDto requestDto)
    {
        return new SkillCategoryEntity()
        {
            ResumeId = requestDto.ResumeId,
            Name = requestDto.Name
        };
    }

    public SkillCategoryResponseDto MapEntityToResponseDto(SkillCategoryEntity entity)
    {
        return new SkillCategoryResponseDto()
        {
            SkillCategoryId = entity.SkillCategoryId,
            ResumeId = entity.ResumeId,
            Name = entity.Name,
            Position = entity.Position
        };
    }
}
