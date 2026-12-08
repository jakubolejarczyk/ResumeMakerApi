using Microsoft.AspNetCore.Mvc;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EducationsController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<string>> Get()
    {
        return await Task.FromResult(Ok("Educations"));
    }
}
