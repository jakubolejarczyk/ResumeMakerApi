using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class ExperienceDescriptionsMapper
{
    public ExperienceDescriptionEntity MapRequestDtoToEntity(ExperienceDescriptionRequestDto requestDto)
    {
        return new ExperienceDescriptionEntity()
        {
            ExperienceId = requestDto.ExperienceId,
            Description = requestDto.Description
        };
    }

    public ExperienceDescriptionResponseDto MapEntityToResponseDto(ExperienceDescriptionEntity entity)
    {
        return new ExperienceDescriptionResponseDto()
        {
            ExperienceId = entity.ExperienceId,
            Description = entity.Description,
            Position = entity.Position
        };
    }
}
