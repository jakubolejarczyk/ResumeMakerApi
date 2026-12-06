namespace ResumeMakerApi.Source.Entities;

public class SkillEntity
{
    // Primary key
    public int SkillId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Foreign key
    public int SkillCategoryId { get; set; }
}
