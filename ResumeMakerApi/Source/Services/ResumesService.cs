using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class ResumesService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(ResumesRequestDto resumesRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The resume has been created."
        };
    }

    public PayloadResponseDto<List<ResumesResponseDto>> ReadByParentId(int parentId)
    {
        var resumes = new List<ResumesResponseDto>()
        {
            new()
            {
                Id = 0,
                UserId = 0,
                JobTitle = "Software Engineer",
                Summary = "Experienced software engineer with a strong background in C# and .NET.",
                Order = 0,
                IsSelected = false
            }
        };
        return new PayloadResponseDto<List<ResumesResponseDto>>()
        {
            Message = "The resumes have been read by the parent id.",
            Payload = resumes
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been moved down."
        };
    }

    public ActionResponseDto Generate(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The resume with id {id} has been generated."
        };
    }
}
