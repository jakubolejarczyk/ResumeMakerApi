using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("experience_descriptions", Schema = "rma")]
public class ExperienceDescriptionEntity
{
    [Key]
    [Required]
    [Column("experience_description_id")]
    public int ExperienceDescriptionId { get; set; }

    [Required]
    [Column("experience_id")]
    [ForeignKey(nameof(ExperienceEntity))]
    public int ExperienceId { get; set; }

    [Required]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column("position")]
    public int Position { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public ExperienceEntity Experience { get; set; } = null!;
}
