namespace ResumeMakerApi.Source.Entities;

public class SkillCategoryEntity
{
    // Primary key
    public int SkillCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Foreign key
    public int ResumeId { get; set; }
}
