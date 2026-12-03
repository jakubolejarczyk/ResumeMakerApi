namespace ResumeMakerApi.Source.Dtos.Requests;

public class ResumesRequestDto
{
    public required int UserId { get; set; }

    public required string JobTitle { get; set; }

    public required string Summary { get; set; }
}
