using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("links", Schema = "rma")]
public class LinkEntity
{
    [Key]
    [Required]
    [Column("link_id")]
    public int LinkId { get; set; }

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(UserEntity))]
    public int UserId { get; set; }

    [Required]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("url")]
    public string Url { get; set; } = string.Empty;

    [Required]
    [Column("is_visible")]
    public bool IsVisible { get; set; }

    [Required]
    [Column("position")]
    public int Position { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public UserEntity User { get; set; } = null!;
}
