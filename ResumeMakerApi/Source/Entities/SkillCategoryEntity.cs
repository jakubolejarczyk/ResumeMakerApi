using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("skill_categories", Schema = "rma")]
public class SkillCategoryEntity
{
    [Key]
    [Required]
    [Column("skill_category_id")]
    public int SkillCategoryId { get; set; }

    [Required]
    [Column("resume_id")]
    [ForeignKey(nameof(ResumeEntity))]
    public int ResumeId { get; set; }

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

    public ResumeEntity Resume { get; set; } = null!;

    public ICollection<SkillEntity> Skills { get; set; } = [];
}
