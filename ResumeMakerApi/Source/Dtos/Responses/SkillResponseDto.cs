namespace ResumeMakerApi.Source.Dtos.Responses;

public class SkillResponseDto
{
    public int SkillId { get; set; }

    public int SkillCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Position { get; set; }
}
