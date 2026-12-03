namespace ResumeMakerApi.Source.Dtos.Requests;

public class SkillsRequestDto
{
    public required int ResumeId { get; set; }

    public required string Category { get; set; }

    public required string Skill { get; set; }
}
