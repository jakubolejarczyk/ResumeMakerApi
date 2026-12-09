using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Mappers;

public class UsersMapper
{
    public UserEntity MapRequestDtoToEntity(UserRequestDto requestDto)
    {
        return new UserEntity()
        {
            FirstName = requestDto.FirstName,
            LastName = requestDto.LastName,
            Email = requestDto.Email,
            PhoneNumber = requestDto.PhoneNumber,
            City = requestDto.City,
            Country = requestDto.Country
        };
    }

    public UserResponseDto MapEntityToResponseDto(UserEntity entity)
    {
        return new UserResponseDto()
        {
            UserId = entity.UserId,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            City = entity.City,
            Country = entity.Country,
            IsSelected = entity.IsSelected,
            Position = entity.Position
        };
    }
}
