namespace ResumeMakerApi.Source.Dtos.Responses;

public class ResumeResponseDto
{
    public int ResumeId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public bool IsSelected { get; set; }

    public int Position { get; set; }
}
