//using Microsoft.AspNetCore.Mvc;
//using ResumeMakerApi.Source.Dtos.Requests;
//using ResumeMakerApi.Source.Dtos.Responses;
//using ResumeMakerApi.Source.Services;

//namespace ResumeMakerApi.Source.Controllers;

//[ApiController]
//[Route("[controller]")]
//public class ResumesController(ResumesService service) : ControllerBase
//{
//    [HttpPost("select/{id}")]
//    public ActionResult<ActionResponseDto> Select(int id)
//    {
//        return Ok(service.Select(id));
//    }

//    [HttpPost("deselect/{id}")]
//    public ActionResult<ActionResponseDto> Deselect(int id)
//    {
//        return Ok(service.Deselect(id));
//    }

//    [HttpGet("parent/{id}")]
//    public ActionResult<PayloadResponseDto<List<ResumesResponseDto>>> ReadByParentId(int id)
//    {
//        return Ok(service.ReadByParentId(id));
//    }

//    [HttpPost]
//    public ActionResult<ActionResponseDto> Create([FromBody] ResumesRequestDto resumesRequestDto)
//    {
//        return Ok(service.Create(resumesRequestDto));
//    }

//    [HttpPut("{id}")]
//    public ActionResult<ActionResponseDto> Update(int id)
//    {
//        return Ok(service.Update(id));
//    }

//    [HttpDelete("{id}")]
//    public ActionResult<ActionResponseDto> Delete(int id)
//    {
//        return Ok(service.Delete(id));
//    }

//    [HttpPost("move-up/{id}")]
//    public ActionResult<ActionResponseDto> MoveUp(int id)
//    {
//        return Ok(service.MoveUp(id));
//    }

//    [HttpPost("move-down/{id}")]
//    public ActionResult<ActionResponseDto> MoveDown(int id)
//    {
//        return Ok(service.MoveDown(id));
//    }

//    [HttpPost("generate/{id}")]
//    public ActionResult<ActionResponseDto> Generate(int id)
//    {
//        return Ok(service.Generate(id));
//    }
//}