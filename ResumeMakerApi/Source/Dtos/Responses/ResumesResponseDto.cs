namespace ResumeMakerApi.Source.Dtos.Responses;

public class ResumesResponseDto
{
    public required int Id { get; set; }

    public required int UserId { get; set; }

    public required string JobTitle { get; set; }

    public required string Summary { get; set; }

    public required int Order { get; set; }

    public required bool IsSelected { get; set; }
}
