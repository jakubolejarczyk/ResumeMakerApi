namespace ResumeMakerApi.Source.Dtos.Responses;

public class ExperienceResponseDto
{
    public int ExperienceId { get; set; }

    public int ResumeId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int Position { get; set; }
}
