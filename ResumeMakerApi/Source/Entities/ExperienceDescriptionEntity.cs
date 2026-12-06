namespace ResumeMakerApi.Source.Entities;

public class ExperienceDescriptionEntity
{
    // Primary key
    public int ExperienceDescriptionId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Foreign key
    public int ExperienceId { get; set; }
}
