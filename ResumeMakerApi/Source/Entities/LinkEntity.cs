using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("links", Schema = "rma")]
public class LinkEntity
{
    [Key]
    [Column("link_id", Order = 0)]
    [Required]
    public int LinkId { get; set; }

    [Column("name", Order = 1)]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Column("url", Order = 2)]
    [Required]
    public string Url { get; set; } = string.Empty;

    [Column("is_active", Order = 3)]
    [Required]
    public bool IsActive { get; set; }

    [Column("order", Order = 4)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 5)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 6)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("user_id", Order = 7)]
    [Required]
    [ForeignKey(nameof(UserEntity))]
    public int UserId { get; set; }

    public UserEntity User { get; set; } = null!;
}
