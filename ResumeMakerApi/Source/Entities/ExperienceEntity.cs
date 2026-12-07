using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("experiences", Schema = "rma")]
public class ExperienceEntity
{
    [Key]
    [Column("experience_id", Order = 0)]
    [Required]
    public int ExperienceId { get; set; }

    [Column("company_name", Order = 1)]
    [Required]
    public string CompanyName { get; set; } = string.Empty;

    [Column("job_title", Order = 2)]
    [Required]
    public string JobTitle { get; set; } = string.Empty;

    [Column("start_date", Order = 3)]
    [Required]
    public DateTime StartDate { get; set; }

    [Column("end_date", Order = 4)]
    public DateTime? EndDate { get; set; }

    [Column("order", Order = 5)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 6)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 7)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("resume_id", Order = 8)]
    [Required]
    [ForeignKey(nameof(ResumeEntity))]
    public int ResumeId { get; set; }

    public ResumeEntity Resume { get; set; } = null!;

    public ICollection<ExperienceDescriptionEntity> ExperienceDescriptions { get; set; } = [];
}
