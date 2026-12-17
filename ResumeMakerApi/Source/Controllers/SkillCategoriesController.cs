using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillCategoriesController(SkillCategoriesService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SkillCategoryRequestDto requestDto)
    {
        var isCreated = await service.Create(requestDto);
        return isCreated ? Created() : BadRequest();
    }

    [HttpGet]
    public async Task<ActionResult<List<SkillCategoryResponseDto>>> ReadAll()
    {
        var responseDto = await service.ReadAll();
        return Ok(responseDto);
    }

    [HttpGet("parent/{resumeId}")]
    public async Task<ActionResult<List<SkillCategoryResponseDto>>> ReadByParentId(int resumeId)
    {
        var responseDto = await service.ReadByParentId(resumeId);
        return Ok(responseDto);
    }

    [HttpGet("{skillCategoryId}")]
    public async Task<ActionResult<SkillCategoryResponseDto?>> ReadById(int skillCategoryId)
    {
        var responseDto = await service.ReadById(skillCategoryId);
        return responseDto is null ? NotFound() : Ok(responseDto);
    }

    [HttpPut("{skillCategoryId}")]
    public async Task<IActionResult> Update(int skillCategoryId, [FromBody] SkillCategoryRequestDto requestDto)
    {
        var isUpdated = await service.Update(skillCategoryId, requestDto);
        return isUpdated ? Ok() : BadRequest();
    }

    [HttpDelete("{skillCategoryId}")]
    public async Task<IActionResult> Delete(int skillCategoryId)
    {
        var isDeleted = await service.Delete(skillCategoryId);
        return isDeleted ? Ok() : NotFound();
    }

    [HttpPost("{skillCategoryId}/move-up")]
    public async Task<IActionResult> MoveUp(int skillCategoryId)
    {
        var isMovedUp = await service.MoveUp(skillCategoryId);
        return isMovedUp ? Ok() : NotFound();
    }

    [HttpPost("{skillCategoryId}/move-down")]
    public async Task<IActionResult> MoveDown(int skillCategoryId)
    {
        var isMovedUp = await service.MoveDown(skillCategoryId);
        return isMovedUp ? Ok() : NotFound();
    }
}
