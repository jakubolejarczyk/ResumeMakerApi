using System.ComponentModel.DataAnnotations;

namespace ResumeMakerApi.Source.Entities;

public class SkillCategoryEntity
{
    [Key]
    public int SkillCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ResumeId { get; set; }

    public ResumeEntity Resume = null!;

    public ICollection<SkillEntity> Skills = [];
}
