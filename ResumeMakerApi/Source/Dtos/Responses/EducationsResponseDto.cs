namespace ResumeMakerApi.Source.Dtos.Responses;

public class EducationsResponseDto
{
    public required int Id { get; set; }

    public required int ResumeId { get; set; }

    public required string InstitutionName { get; set; }

    public required string FieldOfStudy { get; set; }

    public required string Degree { get; set; }

    public required int StartYear { get; set; }

    public int? EndYear { get; set; }

    public required int Order { get; set; }
}
