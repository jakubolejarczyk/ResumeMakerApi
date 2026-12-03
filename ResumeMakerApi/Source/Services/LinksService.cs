using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class LinksService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The link with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The link with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(LinksRequestDto linksRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The link has been created."
        };
    }

    public PayloadResponseDto<List<LinksResponseDto>> ReadByParentId(int parentId)
    {
        var links = new List<LinksResponseDto>()
        {
            new()
            {
                Id = 0,
                UserId = 0,
                Link = "https://example.com",
                Order = 0
            },
            new()
            {
                Id = 1,
                UserId = 0,
                Link = "https://another-example.com",
                Order = 1
            }
        };
        return new PayloadResponseDto<List<LinksResponseDto>>()
        {
            Message = "The links have been read by the parent id.",
            Payload = links
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The link with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The link with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The link with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The link with id {id} has been moved down."
        };
    }
}
