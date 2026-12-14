using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperiencesController(ExperiencesService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ExperienceRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<ExperienceResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{resumeId}")]
    public async Task<ActionResult<List<ExperienceResponseDto>>> ReadByParentId(int resumeId)
    {
        var responseDto = await service.ReadByParentId(resumeId);
        return Ok(responseDto);
    }

    [HttpGet("{experienceId}")]
    public async Task<ActionResult<ExperienceResponseDto?>> ReadById(int experienceId)
    {
        var responseDto = await service.ReadById(experienceId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{experienceId}")]
    public async Task<IActionResult> Update(int experienceId, [FromBody] ExperienceRequestDto requestDto)
    {
        var isUpdated = await service.Update(experienceId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{experienceId}")]
    public async Task<IActionResult> Delete(int experienceId)
    {
        var isDeleted = await service.Delete(experienceId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{experienceId}/move-up")]
    public async Task<IActionResult> MoveUp(int experienceId)
    {
        var isMovedUp = await service.MoveUp(experienceId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{experienceId}/move-down")]
    public async Task<IActionResult> MoveDown(int experienceId)
    {
        var isMovedUp = await service.MoveDown(experienceId);
        return isMovedUp ? Ok() : NotFound();
    }
}
