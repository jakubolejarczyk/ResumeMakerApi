using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;
using System.Net;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(UsersService service) : ControllerBase
{
    [HttpPost("{userId}/select")]
    public async Task<ActionResult<ActionResponseDto>> Select(int userId)
    {
        throw new NotImplementedException();
    }

    [HttpPost("{userId}/deselect")]
    public async Task<ActionResult<ActionResponseDto>> Deselect(int userId)
    {
        throw new NotImplementedException();
    }

    [HttpPost]
    public async Task<ActionResult<ActionResponseDto>> Create([FromBody] UserRequestDto requestDto)
    {
        var responseDto = await service.Create(requestDto);
        return responseDto.StatusCode == HttpStatusCode.Created ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<PayloadResponseDto<List<UserResponseDto>>>> ReadAll()
    {
        throw new NotImplementedException();
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<PayloadResponseDto<UserResponseDto>>> ReadById(int userId)
    {
        throw new NotImplementedException();
    }

    [HttpPut("{userId}")]
    public async Task<ActionResult<ActionResponseDto>> Update(int userId, [FromBody] UserRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("{userId}")]
    public async Task<ActionResult<ActionResponseDto>> Delete(int userId)
    {
        throw new NotImplementedException();
    }

    [HttpPost("{userId}/move-up")]
    public async Task<ActionResult<ActionResponseDto>> MoveUp(int userId)
    {
        throw new NotImplementedException();
    }

    [HttpPost("{userId}/move-down")]
    public async Task<ActionResult<ActionResponseDto>> MoveDown(int userId)
    {
        throw new NotImplementedException();
    }
}
