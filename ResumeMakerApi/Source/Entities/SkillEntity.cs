using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("skills", Schema = "rma")]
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
