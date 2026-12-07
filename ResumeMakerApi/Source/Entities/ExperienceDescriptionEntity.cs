using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("experience_descriptions", Schema = "rma")]
public class ExperienceDescriptionEntity
{
    [Key]
    public int ExperienceDescriptionId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ExperienceId { get; set; }

    public ExperienceEntity Experience = null!;
}
