namespace ResumeMakerApi.Source.Dtos.Responses;

public class ExperiencesResponseDto
{
    public required int Id { get; set; }

    public required int ResumeId { get; set; }

    public required string Company { get; set; }

    public required string JobTitle { get; set; }

    public required string StartDate { get; set; }

    public string? EndDate { get; set; }

    public required int Order { get; set; }
}
