namespace ResumeMakerApi.Source.Dtos.Responses;

public class SkillsResponseDto
{
    public required int Id { get; set; }

    public required int ResumeId { get; set; }

    public required string Category { get; set; }

    public required string Skill { get; set; }

    public required int Order { get; set; }
}
