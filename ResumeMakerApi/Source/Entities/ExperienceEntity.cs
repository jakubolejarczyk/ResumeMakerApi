using System.ComponentModel.DataAnnotations;

namespace ResumeMakerApi.Source.Entities;

public class ExperienceEntity
{
    [Key]
    public int ExperienceId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ResumeId { get; set; }

    public ResumeEntity Resume = null!;

    public ICollection<ExperienceDescriptionEntity> ExperienceDescriptions = [];
}
