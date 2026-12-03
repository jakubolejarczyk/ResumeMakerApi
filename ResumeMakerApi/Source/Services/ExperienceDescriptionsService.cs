using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class ExperienceDescriptionsService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience description with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience description with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(ExperienceDescriptionsRequestDto experienceDescriptionsRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The experience description has been created."
        };
    }

    public PayloadResponseDto<List<ExperienceDescriptionsResponseDto>> ReadByParentId(int parentId)
    {
        var experienceDescriptions = new List<ExperienceDescriptionsResponseDto>()
        {
            new()
            {
                Id = 0,
                ExperienceId = 0,
                Description = "Description A",
                Order = 0
            },
            new()
            {
                Id = 1,
                ExperienceId = 0,
                Description = "Description B",
                Order = 1
            }
        };
        return new PayloadResponseDto<List<ExperienceDescriptionsResponseDto>>()
        {
            Message = "The experience descriptions have been read by the parent id.",
            Payload = experienceDescriptions
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience description with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience description with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience description with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The experience description with id {id} has been moved down."
        };
    }
}
