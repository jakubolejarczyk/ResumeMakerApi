using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class EducationsService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The education with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The education with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(EducationsRequestDto educationsRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The education has been created."
        };
    }

    public PayloadResponseDto<List<EducationsResponseDto>> ReadByParentId(int parentId)
    {
        var educations = new List<EducationsResponseDto>()
        {
            new()
            {
                Id = 0,
                ResumeId = 0,
                InstitutionName = "University of Example",
                FieldOfStudy = "Computer Science",
                Degree = "Bachelor of Science",
                StartYear = 2010,
                EndYear = 2014,
                Order = 0
            }
        };
        return new PayloadResponseDto<List<EducationsResponseDto>>()
        {
            Message = "The educations have been read by the parent id.",
            Payload = educations
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The education with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The education with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The education with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The education with id {id} has been moved down."
        };
    }
}
