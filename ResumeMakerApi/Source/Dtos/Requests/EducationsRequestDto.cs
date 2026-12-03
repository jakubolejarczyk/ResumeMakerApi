namespace ResumeMakerApi.Source.Dtos.Requests;

public class EducationsRequestDto
{
    public required int ResumeId { get; set; }

    public required string InstitutionName { get; set; }

    public required string FieldOfStudy { get; set; }

    public required string Degree { get; set; }

    public required int StartYear { get; set; }

    public int? EndYear { get; set; }
}
