namespace ResumeMakerApi.Source.Dtos.Requests;

public class EducationRequestDto
{
    public int ResumeId { get; set; }

    public string InstitutionName { get; set; } = string.Empty;

    public string FieldOfStudy { get; set; } = string.Empty;

    public string Degree { get; set; } = string.Empty;

    public int StartYear { get; set; }

    public int? EndYear { get; set; }
}
