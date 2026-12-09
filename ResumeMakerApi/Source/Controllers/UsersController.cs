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
        var responseDto = await service.ReadAll();
        if (responseDto.StatusCode == HttpStatusCode.OK)
        {
            return Ok(responseDto.Payload);
        }
        return NotFound();
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<PayloadResponseDto<UserResponseDto>>> ReadById(int userId)
    {
        var responseDto = await service.ReadById(userId);
        if (responseDto.StatusCode == HttpStatusCode.OK)
        {
            return Ok(responseDto.Payload);
        }
        return NotFound();
    }

    [HttpPut("{userId}")]
    public async Task<ActionResult<ActionResponseDto>> Update(int userId, [FromBody] UserRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("{userId}")]
    public async Task<ActionResult<ActionResponseDto>> Delete(int userId)
    {
        var responseDto = await service.Delete(userId);
        if (responseDto.StatusCode == HttpStatusCode.OK)
        {
            return Ok();
        }
        return NotFound();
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
