using System.ComponentModel.DataAnnotations;

namespace ResumeMakerApi.Source.Entities;

public class LinkEntity
{
    [Key]
    public int LinkId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int UserId { get; set; }

    public UserEntity User = null!;
}
