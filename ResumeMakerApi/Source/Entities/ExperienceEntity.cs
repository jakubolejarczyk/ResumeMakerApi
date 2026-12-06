namespace ResumeMakerApi.Source.Entities;

public class ExperienceEntity
{
    // Primary key
    public int ExperienceId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Foreign key
    public int ResumeId { get; set; }
}
