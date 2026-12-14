namespace ResumeMakerApi.Source.Dtos.Responses;

public class ExperienceDescriptionResponseDto
{
    public int ExperienceDescriptionId { get; set; }

    public int ExperienceId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Position { get; set; }
}
