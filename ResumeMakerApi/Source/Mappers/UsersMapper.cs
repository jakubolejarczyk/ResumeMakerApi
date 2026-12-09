using ResumeMakerApi.Source.Dtos.Requests;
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
}
