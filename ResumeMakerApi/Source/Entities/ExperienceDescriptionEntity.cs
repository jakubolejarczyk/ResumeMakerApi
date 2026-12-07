using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("experience_descriptions", Schema = "rma")]
public class ExperienceDescriptionEntity
{
    [Key]
    [Column("experience_description_id", Order = 0)]
    [Required]
    public int ExperienceDescriptionId { get; set; }

    [Column("description", Order = 1)]
    [Required]
    public string Description { get; set; } = string.Empty;

    [Column("order", Order = 2)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 3)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 4)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("experience_id", Order = 5)]
    [Required]
    [ForeignKey(nameof(ExperienceEntity))]
    public int ExperienceId { get; set; }

    public ExperienceEntity Experience { get; set; } = null!;
}
