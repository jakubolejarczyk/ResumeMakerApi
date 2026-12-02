using Microsoft.AspNetCore.Mvc;

namespace ResumeMakerApi.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    [HttpPost("select/{id}")]
    public IActionResult Select(int id)
    {
        return Ok(new
        {
            Message = "Users: select: " + id
        });
    }

    [HttpPost("deselect/{id}")]
    public IActionResult Deselect(int id)
    {
        return Ok(new
        {
            Message = "Users: deselect: " + id
        });
    }

    [HttpGet("{id}")]
    public IActionResult ReadById(int id)
    {
        return Ok(new
        {
            Message = "Users: read by id: " + id
        });
    }

    [HttpGet]
    public IActionResult ReadAll()
    {
        return Ok(new
        {
            Message = "Users: read all"
        });
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok(new
        {
            Message = "Users: create"
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id)
    {
        return Ok(new
        {
            Message = "Users: update: " + id
        });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new
        {
            Message = "Users: delete: " + id
        });
    }

    [HttpPost("move-up/{id}")]
    public IActionResult MoveUp(int id)
    {
        return Ok(new
        {
            Message = "Users: move up " + id
        });
    }

    [HttpPost("move-down/{id}")]
    public IActionResult MoveDown(int id)
    {
        return Ok(new
        {
            Message = "Users: move down: " + id
        });
    }
}