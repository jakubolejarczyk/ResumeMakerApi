using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("skill_categories", Schema = "rma")]
public class SkillCategoryEntity
{
    [Key]
    [Column("skill_category_id", Order = 0)]
    [Required]
    public int SkillCategoryId { get; set; }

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

    [Column("resume_id", Order = 5)]
    [Required]
    [ForeignKey(nameof(ResumeEntity))]
    public int ResumeId { get; set; }

    public ResumeEntity Resume { get; set; } = null!;

    public ICollection<SkillEntity> Skills { get; set; } = [];
}
