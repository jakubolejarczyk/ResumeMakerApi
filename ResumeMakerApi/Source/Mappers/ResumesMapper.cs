using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class ResumesMapper
{
    public ResumeEntity MapRequestDtoToEntity(ResumeRequestDto requestDto)
    {
        return new ResumeEntity()
        {
            UserId = requestDto.UserId,
            Name = requestDto.Name,
            JobTitle = requestDto.JobTitle,
            Summary = requestDto.Summary
        };
    }

    public ResumeResponseDto MapEntityToResponseDto(ResumeEntity entity)
    {
        return new ResumeResponseDto()
        {
            ResumeId = entity.ResumeId,
            UserId = entity.UserId,
            Name = entity.Name,
            JobTitle = entity.JobTitle,
            Summary = entity.Summary,
            IsSelected = entity.IsSelected,
            Position = entity.Position
        };
    }
}
