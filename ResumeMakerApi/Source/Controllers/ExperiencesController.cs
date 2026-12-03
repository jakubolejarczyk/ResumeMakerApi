using Microsoft.AspNetCore.Mvc;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("[controller]")]
public class ExperiencesController : ControllerBase
{
    [HttpPost("select/{id}")]
    public IActionResult Select(int id)
    {
        return Ok(new
        {
            Message = "Experiences: select: " + id
        });
    }

    [HttpPost("deselect/{id}")]
    public IActionResult Deselect(int id)
    {
        return Ok(new
        {
            Message = "Experiences: deselect: " + id
        });
    }

    [HttpGet("{id}")]
    public IActionResult ReadById(int id)
    {
        return Ok(new
        {
            Message = "Experiences: read by id: " + id
        });
    }

    [HttpGet("parent/{id}")]
    public IActionResult ReadByParentId(int id)
    {
        return Ok(new
        {
            Message = "Experiences: read by parent id: " + id
        });
    }

    [HttpGet]
    public IActionResult ReadAll()
    {
        return Ok(new
        {
            Message = "Experiences: read all"
        });
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok(new
        {
            Message = "Experiences: create"
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id)
    {
        return Ok(new
        {
            Message = "Experiences: update: " + id
        });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new
        {
            Message = "Experiences: delete: " + id
        });
    }

    [HttpPost("move-up/{id}")]
    public IActionResult MoveUp(int id)
    {
        return Ok(new
        {
            Message = "Experiences: move up " + id
        });
    }

    [HttpPost("move-down/{id}")]
    public IActionResult MoveDown(int id)
    {
        return Ok(new
        {
            Message = "Experiences: move down: " + id
        });
    }
}