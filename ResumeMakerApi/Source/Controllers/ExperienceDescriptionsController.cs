using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperienceDescriptionsController(ExperienceDescriptionsService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ExperienceDescriptionRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<ExperienceDescriptionResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{experienceId}")]
    public async Task<ActionResult<List<ExperienceDescriptionResponseDto>>> ReadByParentId(int experienceId)
    {
        var responseDto = await service.ReadByParentId(experienceId);
        return Ok(responseDto);
    }

    [HttpGet("{experienceDescriptionId}")]
    public async Task<ActionResult<ExperienceDescriptionResponseDto?>> ReadById(int experienceDescriptionId)
    {
        var responseDto = await service.ReadById(experienceDescriptionId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{experienceDescriptionId}")]
    public async Task<IActionResult> Update(int experienceDescriptionId, [FromBody] ExperienceDescriptionRequestDto requestDto)
    {
        var isUpdated = await service.Update(experienceDescriptionId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{experienceDescriptionId}")]
    public async Task<IActionResult> Delete(int experienceDescriptionId)
    {
        var isDeleted = await service.Delete(experienceDescriptionId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{experienceDescriptionId}/move-up")]
    public async Task<IActionResult> MoveUp(int experienceDescriptionId)
    {
        var isMovedUp = await service.MoveUp(experienceDescriptionId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{experienceDescriptionId}/move-down")]
    public async Task<IActionResult> MoveDown(int experienceDescriptionId)
    {
        var isMovedUp = await service.MoveDown(experienceDescriptionId);
        return isMovedUp ? Ok() : NotFound();
    }
}
