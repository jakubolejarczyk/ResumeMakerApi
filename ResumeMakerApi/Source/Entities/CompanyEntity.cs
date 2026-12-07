using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeMakerApi.Source.Entities;

[Table("companies", Schema = "rma")]
public class CompanyEntity
{
    [Key]
    public int CompanyId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string Website { get; set; } = string.Empty;

    public string WorkMode { get; set; } = string.Empty;

    public DateTime AppliedAt { get; set; }

    public string ApplicationStatus { get; set; } = string.Empty;

    public string GDPRClause { get; set; } = string.Empty;

    public bool ShowGDPRClause { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int UserId { get; set; }

    public UserEntity User = null!;
}
