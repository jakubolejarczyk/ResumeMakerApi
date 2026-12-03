namespace ResumeMakerApi.Source.Dtos.Responses;

public class CompaniesResponseDto
{
    public required int Id { get; set; }

    public required int ResumeId { get; set; }

    public required string CompanyName { get; set; }

    public required string GDPRClause { get; set; }

    public required bool ShowGDPRClause { get; set; }

    public required int Order { get; set; }
}
