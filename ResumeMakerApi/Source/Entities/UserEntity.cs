using System.ComponentModel.DataAnnotations;

namespace ResumeMakerApi.Source.Entities;

public class UserEntity
{
    [Key]
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ICollection<ResumeEntity> Resumes = [];

    public ICollection<LinkEntity> Links = [];

    public ICollection<CompanyEntity> Companies = [];
}
