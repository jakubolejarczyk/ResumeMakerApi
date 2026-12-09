using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("users", Schema = "rma")]
[Index(nameof(Email), IsUnique = true)]
public class UserEntity
{
    [Key]
    [Required]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Column("phone_number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [Column("city")]
    public string City { get; set; } = string.Empty;

    [Required]
    [Column("country")]
    public string Country { get; set; } = string.Empty;

    [Required]
    [Column("is_selected")]
    public bool IsSelected { get; set; }

    [Required]
    [Column("position")]
    public int Position { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public ICollection<LinkEntity> Links { get; set; } = [];

    public ICollection<CompanyEntity> Companies { get; set; } = [];

    public ICollection<ResumeEntity> Resumes { get; set; } = [];
}
