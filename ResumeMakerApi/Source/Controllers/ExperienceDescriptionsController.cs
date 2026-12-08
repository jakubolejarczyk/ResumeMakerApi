using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperienceDescriptionsController(ExperienceDescriptionsService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<string>> ReadAll()
    {
        var data = service.ReadAll();
        var response = Ok(data);
        return await Task.FromResult(response);
    }
}
