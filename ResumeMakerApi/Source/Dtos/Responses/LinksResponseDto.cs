namespace ResumeMakerApi.Source.Dtos.Responses;

public class LinksResponseDto
{
    public required int Id { get; set; }

    public required int UserId { get; set; }

    public required string Link { get; set; }

    public required int Order { get; set; }
}
