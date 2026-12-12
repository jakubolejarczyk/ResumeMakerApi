namespace ResumeMakerApi.Source.Dtos.Responses;

public class LinkResponseDto
{
    public int LinkId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public bool IsVisible { get; set; }

    public int Position { get; set; }
}
