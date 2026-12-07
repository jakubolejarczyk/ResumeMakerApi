using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("resumes", Schema = "rma")]
public class ResumeEntity
{
    [Key]
    public int ResumeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int UserId { get; set; }

    public UserEntity User = null!;

    public ICollection<SkillCategoryEntity> SkillCategories = [];

    public ICollection<EducationEntity> Educations = [];

    public ICollection<ExperienceEntity> Experiences = [];
}
