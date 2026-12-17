namespace ResumeMakerApi.Source.Dtos.Responses;

public class SkillCategoryResponseDto
{
    public int SkillCategoryId { get; set; }

    public int ResumeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Position { get; set; }
}
