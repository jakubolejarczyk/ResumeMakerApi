using System.Net;

namespace ResumeMakerApi.Source.Dtos.Responses;

public class ActionResponseDto
{
    public HttpStatusCode StatusCode { get; set; }

    public string Message { get; set; } = string.Empty;
}
