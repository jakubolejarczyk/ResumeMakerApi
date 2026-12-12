using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LinksController(LinksService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LinkRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<LinkResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{userId}")]
    public async Task<ActionResult<List<LinkResponseDto>>> ReadByParentId(int userId)
    {
        var responseDto = await service.ReadByParentId(userId);
        return Ok(responseDto);
    }

    [HttpGet("{linkId}")]
    public async Task<ActionResult<LinkResponseDto?>> ReadById(int linkId)
    {
        var responseDto = await service.ReadById(linkId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{linkId}")]
    public async Task<IActionResult> Update(int linkId, [FromBody] LinkRequestDto requestDto)
    {
        var isUpdated = await service.Update(linkId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{linkId}")]
    public async Task<IActionResult> Delete(int linkId)
    {
        var isDeleted = await service.Delete(linkId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{linkId}/move-up")]
    public async Task<IActionResult> MoveUp(int linkId)
    {
        var isMovedUp = await service.MoveUp(linkId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{linkId}/move-down")]
    public async Task<IActionResult> MoveDown(int linkId)
    {
        var isMovedUp = await service.MoveDown(linkId);
        return isMovedUp ? Ok() : NotFound();
    }
}
