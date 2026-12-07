using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("skills", Schema = "rma")]
public class SkillEntity
{
    [Key]
    [Column("skill_id", Order = 0)]
    [Required]
    public int SkillId { get; set; }

    [Column("name", Order = 1)]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Column("order", Order = 2)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 3)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 4)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("skill_category_id", Order = 5)]
    [Required]
    [ForeignKey(nameof(SkillCategoryEntity))]
    public int SkillCategoryId { get; set; }

    public SkillCategoryEntity SkillCategory { get; set; } = null!;
}
