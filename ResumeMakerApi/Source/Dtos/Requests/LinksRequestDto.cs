namespace ResumeMakerApi.Source.Dtos.Requests;

public class LinksRequestDto
{
    public required int UserId { get; set; }

    public required string Link { get; set; }
}
