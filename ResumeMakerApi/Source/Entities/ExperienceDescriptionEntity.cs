namespace ResumeMakerApi.Source.Entities;

public class ExperienceDescriptionEntity
{
    public int Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ExperienceId { get; set; }

    public ExperienceEntity Experience = null!;
}
