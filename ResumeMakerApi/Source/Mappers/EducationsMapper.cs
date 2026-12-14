using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class EducationsMapper
{
    public EducationEntity MapRequestDtoToEntity(EducationRequestDto requestDto)
    {
        return new EducationEntity()
        {
            ResumeId = requestDto.ResumeId,
            InstitutionName = requestDto.InstitutionName,
            FieldOfStudy = requestDto.FieldOfStudy,
            Degree = requestDto.Degree,
            StartYear = requestDto.StartYear,
            EndYear = requestDto.EndYear
        };
    }

    public EducationResponseDto MapEntityToResponseDto(EducationEntity entity)
    {
        return new EducationResponseDto()
        {
            EducationId = entity.EducationId,
            ResumeId = entity.ResumeId,
            InstitutionName = entity.InstitutionName,
            FieldOfStudy = entity.FieldOfStudy,
            Degree = entity.Degree,
            StartYear = entity.StartYear,
            EndYear = entity.EndYear,
            Position = entity.Position
        };
    }
}
