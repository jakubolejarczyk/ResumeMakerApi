using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class LinksMapper
{
    public LinkEntity MapRequestDtoToEntity(LinkRequestDto requestDto)
    {
        return new LinkEntity()
        {
            UserId = requestDto.UserId,
            Name = requestDto.Name,
            Url = requestDto.Url,
            IsVisible = requestDto.IsVisible
        };
    }

    public LinkResponseDto MapEntityToResponseDto(LinkEntity entity)
    {
        return new LinkResponseDto()
        {
            LinkId = entity.LinkId,
            UserId = entity.UserId,
            Name = entity.Name,
            Url = entity.Url,
            IsVisible = entity.IsVisible,
            Position = entity.Position
        };
    }
}
