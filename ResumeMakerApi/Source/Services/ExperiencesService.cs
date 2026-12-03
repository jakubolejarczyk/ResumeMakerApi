using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class ExperiencesService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(ExperiencesRequestDto experiencesRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The experience has been created."
        };
    }

    public PayloadResponseDto<List<ExperiencesResponseDto>> ReadByParentId(int parentId)
    {
        var experiences = new List<ExperiencesResponseDto>()
        {
            new()
            {
                Id = 0,
                ResumeId = 0,
                Company = "Company A",
                JobTitle = "Job Title A",
                StartDate = "2020-01-01",
                EndDate = "2021-01-01",
                Order = 0
            },
            new()
            {
                Id = 1,
                ResumeId = 0,
                Company = "Company B",
                JobTitle = "Job Title B",
                StartDate = "2021-01-01",
                EndDate = "2022-01-01",
                Order = 1
            }
        };
        return new PayloadResponseDto<List<ExperiencesResponseDto>>()
        {
            Message = "The experiences have been read by the parent id.",
            Payload = experiences
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience with id {id} has been moved down."
        };
    }
}
