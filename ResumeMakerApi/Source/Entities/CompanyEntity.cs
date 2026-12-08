using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("companies", Schema = "rma")]
public class CompanyEntity
{
    [Key]
    [Column("company_id", Order = 0)]
    [Required]
    public int CompanyId { get; set; }

    [Column("name", Order = 1)]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Column("job_title", Order = 2)]
    [Required]
    public string JobTitle { get; set; } = string.Empty;

    [Column("city", Order = 3)]
    [Required]
    public string City { get; set; } = string.Empty;

    [Column("country", Order = 4)]
    [Required]
    public string Country { get; set; } = string.Empty;

    [Column("website", Order = 5)]
    [Required]
    public string Website { get; set; } = string.Empty;

    [Column("work_mode", Order = 6)]
    [Required]
    public string WorkMode { get; set; } = string.Empty;

    [Column("applied_at", Order = 7)]
    [Required]
    public DateTime AppliedAt { get; set; }

    [Column("application_status", Order = 8)]
    [Required]
    public string ApplicationStatus { get; set; } = string.Empty;

    [Column("gdpr_clause", Order = 9)]
    [Required]
    public string GDPRClause { get; set; } = string.Empty;

    [Column("show_gdpr_clause", Order = 10)]
    [Required]
    public bool ShowGDPRClause { get; set; }

    [Column("is_selected", Order = 11)]
    [Required]
    public bool IsSelected { get; set; }

    [Column("order", Order = 12)]
    [Required]
    public int Order { get; set; }

    [Column("created_at", Order = 13)]
    [Required]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", Order = 14)]
    [Required]
    public DateTime UpdatedAt { get; set; }

    [Column("user_id", Order = 15)]
    [Required]
    [ForeignKey(nameof(UserEntity))]
    public int UserId { get; set; }

    public UserEntity User { get; set; } = null!;
}
