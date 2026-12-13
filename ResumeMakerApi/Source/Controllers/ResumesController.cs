using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumesController(ResumesService service) : ControllerBase
{
    [HttpPost("{resumeId}/select")]
    public async Task<IActionResult> Select(int resumeId)
    {
        var isSelected = await service.Select(resumeId);
        return isSelected ? Ok() : NotFound();
    }

    [HttpPost("{resumeId}/deselect")]
    public async Task<IActionResult> Deselect(int resumeId)
    {
        var isDeselected = await service.Deselect(resumeId);
        return isDeselected ? Ok() : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ResumeRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<ResumeResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{userId}")]
    public async Task<ActionResult<List<ResumeResponseDto>>> ReadByParentId(int userId)
    {
        var responseDto = await service.ReadByParentId(userId);
        return Ok(responseDto);
    }

    [HttpGet("{resumeId}")]
    public async Task<ActionResult<ResumeResponseDto?>> ReadById(int resumeId)
    {
        var responseDto = await service.ReadById(resumeId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{resumeId}")]
    public async Task<IActionResult> Update(int resumeId, [FromBody] ResumeRequestDto requestDto)
    {
        var isUpdated = await service.Update(resumeId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{resumeId}")]
    public async Task<IActionResult> Delete(int resumeId)
    {
        var isDeleted = await service.Delete(resumeId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{resumeId}/move-up")]
    public async Task<IActionResult> MoveUp(int resumeId)
    {
        var isMovedUp = await service.MoveUp(resumeId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{resumeId}/move-down")]
    public async Task<IActionResult> MoveDown(int resumeId)
    {
        var isMovedUp = await service.MoveDown(resumeId);
        return isMovedUp ? Ok() : NotFound();
    }
}
