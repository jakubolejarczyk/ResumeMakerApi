using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(UsersService service) : ControllerBase
{
    [HttpPost("{userId}/select")]
    public async Task<IActionResult> Select(int userId)
    {
        var isSelected = await service.Select(userId);
        return isSelected ? Ok() : NotFound();
    }

    [HttpPost("{userId}/deselect")]
    public async Task<IActionResult> Deselect(int userId)
    {
        var isDeselected = await service.Deselect(userId);
        return isDeselected ? Ok() : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<UserResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<UserResponseDto?>> ReadById(int userId)
    {
        var responseDto = await service.ReadById(userId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> Update(int userId, [FromBody] UserRequestDto requestDto)
    {
        var isUpdated = await service.Update(userId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Delete(int userId)
    {
        var isDeleted = await service.Delete(userId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{userId}/move-up")]
    public async Task<IActionResult> MoveUp(int userId)
    {
        var isMovedUp = await service.MoveUp(userId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{userId}/move-down")]
    public async Task<IActionResult> MoveDown(int userId)
    {
        var isMovedUp = await service.MoveDown(userId);
        return isMovedUp ? Ok() : NotFound();
    }
}
