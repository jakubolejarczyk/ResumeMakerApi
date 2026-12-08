using Microsoft.AspNetCore.Mvc;
using ResumeMakerApi.Source.Entities;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(UsersService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserEntity>>> ReadAll()
    {
        return Ok(service.ReadAll());
    }
}
