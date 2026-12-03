namespace ResumeMakerApi.Source.Dtos.Responses;

public class ExperienceDescriptionsResponseDto
{
    public required int Id { get; set; }

    public required int ExperienceId { get; set; }

    public required string Description { get; set; }

    public required int Order { get; set; }
}
