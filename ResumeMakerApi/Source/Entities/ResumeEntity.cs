using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("resumes", Schema = "rma")]
public class ResumeEntity
{
    [Key]
    [Required]
    [Column("resume_id")]
    public int ResumeId { get; set; }

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(UserEntity))]
    public int UserId { get; set; }

    [Required]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("job_title")]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    [Column("summary")]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [Column("is_selected")]
    public bool IsSelected { get; set; }

    [Required]
    [Column("position")]
    public int Position { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public UserEntity User { get; set; } = null!;

    public ICollection<SkillCategoryEntity> SkillCategories { get; set; } = [];

    public ICollection<EducationEntity> Educations { get; set; } = [];

    public ICollection<ExperienceEntity> Experiences { get; set; } = [];
}
