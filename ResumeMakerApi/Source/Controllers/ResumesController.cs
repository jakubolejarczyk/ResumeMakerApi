using Microsoft.AspNetCore.Mvc;

namespace ResumeMakerApi.Source.Controllers;

[ApiController]
[Route("[controller]")]
public class ResumesController : ControllerBase
{
    [HttpPost("select/{id}")]
    public IActionResult Select(int id)
    {
        return Ok(new
        {
            Message = "Resumes: select: " + id
        });
    }

    [HttpPost("deselect/{id}")]
    public IActionResult Deselect(int id)
    {
        return Ok(new
        {
            Message = "Resumes: deselect: " + id
        });
    }

    [HttpGet("{id}")]
    public IActionResult ReadById(int id)
    {
        return Ok(new
        {
            Message = "Resumes: read by id: " + id
        });
    }

    [HttpGet("parent/{id}")]
    public IActionResult ReadByParentId(int id)
    {
        return Ok(new
        {
            Message = "Resumes: read by parent id: " + id
        });
    }

    [HttpGet]
    public IActionResult ReadAll()
    {
        return Ok(new
        {
            Message = "Resumes: read all"
        });
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok(new
        {
            Message = "Resumes: create"
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id)
    {
        return Ok(new
        {
            Message = "Resumes: update: " + id
        });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new
        {
            Message = "Resumes: delete: " + id
        });
    }

    [HttpPost("move-up/{id}")]
    public IActionResult MoveUp(int id)
    {
        return Ok(new
        {
            Message = "Resumes: move up " + id
        });
    }

    [HttpPost("move-down/{id}")]
    public IActionResult MoveDown(int id)
    {
        return Ok(new
        {
            Message = "Resumes: move down: " + id
        });
    }

    [HttpPost("generate/{id}")]
    public IActionResult Generate(int id)
    {
        return Ok(new
        {
            Message = "Resumes: generate: " + id
        });
    }
}