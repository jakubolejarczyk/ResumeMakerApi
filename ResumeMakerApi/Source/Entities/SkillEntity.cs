using System.ComponentModel.DataAnnotations;

namespace ResumeMakerApi.Source.Entities;

public class SkillEntity
{
    [Key]
    public int SkillId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int SkillCategoryId { get; set; }

    public SkillCategoryEntity SkillCategory = null!;
}
