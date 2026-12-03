using Microsoft.AspNetCore.Mvc;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("[controller]")]
public class EducationsController : ControllerBase
{
    [HttpPost("select/{id}")]
    public IActionResult Select(int id)
    {
        return Ok(new
        {
            Message = "Educations: select: " + id
        });
    }

    [HttpPost("deselect/{id}")]
    public IActionResult Deselect(int id)
    {
        return Ok(new
        {
            Message = "Educations: deselect: " + id
        });
    }

    [HttpGet("{id}")]
    public IActionResult ReadById(int id)
    {
        return Ok(new
        {
            Message = "Educations: read by id: " + id
        });
    }

    [HttpGet("parent/{id}")]
    public IActionResult ReadByParentId(int id)
    {
        return Ok(new
        {
            Message = "Educations: read by parent id: " + id
        });
    }

    [HttpGet]
    public IActionResult ReadAll()
    {
        return Ok(new
        {
            Message = "Educations: read all"
        });
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok(new
        {
            Message = "Educations: create"
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id)
    {
        return Ok(new
        {
            Message = "Educations: update: " + id
        });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new
        {
            Message = "Educations: delete: " + id
        });
    }

    [HttpPost("move-up/{id}")]
    public IActionResult MoveUp(int id)
    {
        return Ok(new
        {
            Message = "Educations: move up " + id
        });
    }

    [HttpPost("move-down/{id}")]
    public IActionResult MoveDown(int id)
    {
        return Ok(new
        {
            Message = "Educations: move down: " + id
        });
    }
}