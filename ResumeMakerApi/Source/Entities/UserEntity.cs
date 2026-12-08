using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("users", Schema = "rma")]
public class UserEntity
{
    [Key]
    [Column("user_id", Order = 0)]
    [Required]
    public int UserId { get; set; }

    [Column("first_name", Order = 1)]
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name", Order = 2)]
    [Required]
    public string LastName { get; set; } = string.Empty;

    [Column("email", Order = 3)]
    [Required]
    public string Email { get; set; } = string.Empty;

    [Column("phone_number", Order = 4)]
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Column("city", Order = 5)]
    [Required]
    public string City { get; set; } = string.Empty;

    [Column("country", Order = 6)]
    [Required]
    public string Country { get; set; } = string.Empty;

    [Column("is_selected", Order = 7)]
    [Required]
    public bool IsSelected { get; set; }

    [Column("order", Order = 8)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 9)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 10)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    public ICollection<ResumeEntity> Resumes { get; set; } = [];

    public ICollection<LinkEntity> Links { get; set; } = [];

    public ICollection<CompanyEntity> Companies { get; set; } = [];
}
