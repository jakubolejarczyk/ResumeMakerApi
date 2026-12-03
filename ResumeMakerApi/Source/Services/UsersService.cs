using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class UsersService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The user with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The user with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(UsersRequestDto usersRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The user has been created."
        };
    }

    public PayloadResponseDto<List<UsersResponseDto>> ReadAll()
    {
        var users = new List<UsersResponseDto>()
        {
            new()
            {
                Id = 0,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                CountryCode = "+1",
                NationalNumber = "1234567890",
                City = "New York",
                Country = "USA",
                Order = 0,
                IsSelected = false
            },
            new()
            {
                Id = 1,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                CountryCode = "+1",
                NationalNumber = "0987654321",
                City = "Los Angeles",
                Country = "USA",
                Order = 1,
                IsSelected = false
            }
        };
        return new PayloadResponseDto<List<UsersResponseDto>>()
        {
            Message = "The users have been read.",
            Payload = users
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The user with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The user with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The user with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The user with id {id} has been moved down."
        };
    }
}
