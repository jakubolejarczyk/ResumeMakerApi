namespace ResumeMakerApi.Source.Dtos.Requests;

public class ExperiencesRequestDto
{
    public required int ResumeId { get; set; }

    public required string Company { get; set; }

    public required string JobTitle { get; set; }

    public required string StartDate { get; set; }

    public string? EndDate { get; set; }
}
