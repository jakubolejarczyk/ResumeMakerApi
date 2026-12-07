using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("educatiions", Schema = "rma")]
public class EducationEntity
{
    [Key]
    [Column("education_id", Order = 0)]
    [Required]
    public int EducationId { get; set; }

    [Column("institution_name", Order = 1)]
    [Required]
    public string InstitutionName { get; set; } = string.Empty;

    [Column("field_of_study", Order = 2)]
    [Required]
    public string FieldOfStudy { get; set; } = string.Empty;

    [Column("degree", Order = 3)]
    [Required]
    public string Degree { get; set; } = string.Empty;

    [Column("start_date", Order = 4)]
    [Required]
    public DateTime StartDate { get; set; }

    [Column("end_date", Order = 5)]
    public DateTime? EndDate { get; set; }

    [Column("order", Order = 6)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 7)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 8)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("resume_id", Order = 9)]
    [Required]
    [ForeignKey(nameof(ResumeEntity))]
    public int ResumeId { get; set; }

    public ResumeEntity Resume { get; set; } = null!;
}
