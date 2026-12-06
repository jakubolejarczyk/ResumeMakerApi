namespace ResumeMakerApi.Source.Entities;

public class LinkEntity
{
    // Primary key
    public int LinkId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Foreign key
    public int UserId { get; set; }
}
