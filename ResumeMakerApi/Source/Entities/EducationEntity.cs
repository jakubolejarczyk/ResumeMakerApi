namespace ResumeMakerApi.Source.Entities;

public class EducationEntity
{
    public int Id { get; set; }

    public string InstitutionName { get; set; } = string.Empty;

    public string FieldOfStudy { get; set; } = string.Empty;

    public string Degree { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ResumeId { get; set; }

    public ResumeEntity Resume = null!;
}
