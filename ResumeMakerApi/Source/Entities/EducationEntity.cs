using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("educations", Schema = "rma")]
public class EducationEntity
{
    [Key]
    [Required]
    [Column("education_id")]
    public int EducationId { get; set; }

    [Required]
    [Column("resume_id")]
    [ForeignKey(nameof(ResumeEntity))]
    public int ResumeId { get; set; }

    [Required]
    [Column("institution_name")]
    public string InstitutionName { get; set; } = string.Empty;

    [Required]
    [Column("field_of_study")]
    public string FieldOfStudy { get; set; } = string.Empty;

    [Required]
    [Column("degree")]
    public string Degree { get; set; } = string.Empty;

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
}
