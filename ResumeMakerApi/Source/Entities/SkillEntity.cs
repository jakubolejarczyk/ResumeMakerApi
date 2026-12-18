using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("skills", Schema = "rma")]
public class SkillEntity
{
    [Key]
    [Required]
    [Column("skill_id")]
    public int SkillId { get; set; }

    [Required]
    [Column("skill_category_id")]
    [ForeignKey(nameof(SkillCategoryEntity))]
    public int SkillCategoryId { get; set; }

    [Required]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("position")]
    public int Position { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public SkillCategoryEntity SkillCategory { get; set; } = null!;
}
