namespace ResumeMakerApi.Source.Dtos.Responses;

public class PayloadResponseDto<TPayload> : ActionResponseDto
{
    public TPayload? Payload { get; set; }
}
