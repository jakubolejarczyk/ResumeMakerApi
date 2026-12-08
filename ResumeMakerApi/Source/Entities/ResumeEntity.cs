using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("resumes", Schema = "rma")]
public class ResumeEntity
{
    [Key]
    [Column("resume_id", Order = 0)]
    [Required]
    public int ResumeId { get; set; }

    [Column("name", Order = 1)]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Column("job_title", Order = 2)]
    [Required]
    public string JobTitle { get; set; } = string.Empty;

    [Column("summary", Order = 3)]
    [Required]
    public string Summary { get; set; } = string.Empty;

    [Column("is_selected", Order = 4)]
    [Required]
    public bool IsSelected { get; set; }

    [Column("order", Order = 5)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 6)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 7)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("user_id", Order = 8)]
    [Required]
    [ForeignKey(nameof(UserEntity))]
    public int UserId { get; set; }

    public UserEntity User { get; set; } = null!;

    public ICollection<SkillCategoryEntity> SkillCategories { get; set; } = [];

    public ICollection<EducationEntity> Educations { get; set; } = [];

    public ICollection<ExperienceEntity> Experiences { get; set; } = [];
}
