using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("skill_categories", Schema = "rma")]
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
