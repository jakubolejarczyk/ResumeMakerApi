using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    [HttpPost("select/{id}")]
    public ActionResult<ActionResponseDto> Select(int id)
    {
        var response = new ActionResponseDto()
        {
            Message = $"The user with id {id} has been selected."
        };
        return Ok(response);
    }

    [HttpPost("deselect/{id}")]
    public ActionResult<ActionResponseDto> Deselect(int id)
    {
        var response = new ActionResponseDto()
        {
            Message = $"The user with id {id} has been deselected."
        };
        return Ok(response);
    }

    [HttpPost]
    public ActionResult<ActionResponseDto> Create([FromBody] UsersRequestDto usersRequestDto)
    {
        Console.WriteLine(usersRequestDto.FirstName);
        var response = new ActionResponseDto()
        {
            Message = "The user has been created."
        };
        return Ok(response);
    }

    [HttpGet]
    public ActionResult<PayloadResponseDto<List<UsersResponseDto>>> ReadAll()
    {
        var users = new List<UsersResponseDto>()
        {
            new UsersResponseDto()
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
            new UsersResponseDto()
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
        return Ok(new PayloadResponseDto<List<UsersResponseDto>>()
        {
            Message = "The users have been read.",
            Payload = users
        });
    }

    [HttpPut("{id}")]
    public ActionResult<ActionResponseDto> Update(int id)
    {
        var response = new ActionResponseDto()
        {
            Message = $"The user with id {id} has been updated."
        };
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public ActionResult<ActionResponseDto> Delete(int id)
    {
        var response = new ActionResponseDto()
        {
            Message = $"The user with id {id} has been deleted."
        };
        return Ok(response);
    }

    [HttpPost("move-up/{id}")]
    public ActionResult<ActionResponseDto> MoveUp(int id)
    {
        var response = new ActionResponseDto()
        {
            Message = $"The user with id {id} has been moved up."
        };
        return Ok(response);
    }

    [HttpPost("move-down/{id}")]
    public ActionResult<ActionResponseDto> MoveDown(int id)
    {
        var response = new ActionResponseDto()
        {
            Message = $"The user with id {id} has been moved down."
        };
        return Ok(response);
    }
}