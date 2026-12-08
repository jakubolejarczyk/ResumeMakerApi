using Microsoft.AspNetCore.Mvc;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillCategoriesController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<string>> Get()
    {
        return await Task.FromResult(Ok("SkillCategories"));
    }
}
