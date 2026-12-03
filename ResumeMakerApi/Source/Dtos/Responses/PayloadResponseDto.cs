namespace ResumeMakerApi.Source.Dtos.Responses;

public class PayloadResponseDto<TPayload> : ActionResponseDto
{
    public required TPayload Payload { get; set; }
}
