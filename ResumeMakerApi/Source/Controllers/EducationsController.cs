using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EducationsController(EducationsService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EducationRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<EducationResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{resumeId}")]
    public async Task<ActionResult<List<EducationResponseDto>>> ReadByParentId(int resumeId)
    {
        var responseDto = await service.ReadByParentId(resumeId);
        return Ok(responseDto);
    }

    [HttpGet("{educationId}")]
    public async Task<ActionResult<EducationResponseDto?>> ReadById(int educationId)
    {
        var responseDto = await service.ReadById(educationId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{educationId}")]
    public async Task<IActionResult> Update(int educationId, [FromBody] EducationRequestDto requestDto)
    {
        var isUpdated = await service.Update(educationId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{educationId}")]
    public async Task<IActionResult> Delete(int educationId)
    {
        var isDeleted = await service.Delete(educationId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{educationId}/move-up")]
    public async Task<IActionResult> MoveUp(int educationId)
    {
        var isMovedUp = await service.MoveUp(educationId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{educationId}/move-down")]
    public async Task<IActionResult> MoveDown(int educationId)
    {
        var isMovedUp = await service.MoveDown(educationId);
        return isMovedUp ? Ok() : NotFound();
    }
}
