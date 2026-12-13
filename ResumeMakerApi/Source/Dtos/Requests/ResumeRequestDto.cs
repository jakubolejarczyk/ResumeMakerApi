namespace ResumeMakerApi.Source.Dtos.Requests;

public class ResumeRequestDto
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;
}
