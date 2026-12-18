using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController(SkillsService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SkillRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<SkillResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{skillCategoryId}")]
    public async Task<ActionResult<List<SkillResponseDto>>> ReadByParentId(int skillCategoryId)
    {
        var responseDto = await service.ReadByParentId(skillCategoryId);
        return Ok(responseDto);
    }

    [HttpGet("{skillId}")]
    public async Task<ActionResult<SkillResponseDto?>> ReadById(int skillId)
    {
        var responseDto = await service.ReadById(skillId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{skillId}")]
    public async Task<IActionResult> Update(int skillId, [FromBody] SkillRequestDto requestDto)
    {
        var isUpdated = await service.Update(skillId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{skillId}")]
    public async Task<IActionResult> Delete(int skillId)
    {
        var isDeleted = await service.Delete(skillId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{skillId}/move-up")]
    public async Task<IActionResult> MoveUp(int skillId)
    {
        var isMovedUp = await service.MoveUp(skillId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{skillId}/move-down")]
    public async Task<IActionResult> MoveDown(int skillId)
    {
        var isMovedUp = await service.MoveDown(skillId);
        return isMovedUp ? Ok() : NotFound();
    }
}
