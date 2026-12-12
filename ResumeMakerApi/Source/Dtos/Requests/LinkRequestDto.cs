namespace ResumeMakerApi.Source.Dtos.Requests;

public class LinkRequestDto
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public bool IsVisible { get; set; }
}
