using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("experiences", Schema = "rma")]
public class ExperienceEntity
{
    [Key]
    [Required]
    [Column("experience_id")]
    public int ExperienceId { get; set; }

    [Required]
    [Column("resume_id")]
    [ForeignKey(nameof(ResumeEntity))]
    public int ResumeId { get; set; }

    [Required]
    [Column("company_name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [Column("job_title")]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    [Column("start_date")]
    public DateTime StartDate { get; set; }

    [Column("end_date")]
    public DateTime? EndDate { get; set; }

    [Required]
    [Column("position")]
    public int Position { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public ResumeEntity Resume { get; set; } = null!;

    public ICollection<ExperienceDescriptionEntity> ExperienceDescriptions { get; set; } = [];
}
