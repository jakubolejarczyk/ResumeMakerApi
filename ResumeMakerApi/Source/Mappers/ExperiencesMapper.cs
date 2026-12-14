using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class ExperiencesMapper
{
    public ExperienceEntity MapRequestDtoToEntity(ExperienceRequestDto requestDto)
    {
        return new ExperienceEntity()
        {
            ResumeId = requestDto.ResumeId,
            CompanyName = requestDto.CompanyName,
            JobTitle = requestDto.JobTitle,
            StartDate = requestDto.StartDate,
            EndDate = requestDto.EndDate
        };
    }

    public ExperienceResponseDto MapEntityToResponseDto(ExperienceEntity entity)
    {
        return new ExperienceResponseDto()
        {
            ExperienceId = entity.ExperienceId,
            ResumeId = entity.ResumeId,
            CompanyName = entity.CompanyName,
            JobTitle = entity.JobTitle,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Position = entity.Position
        };
    }
}
