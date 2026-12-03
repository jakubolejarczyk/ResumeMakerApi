namespace ResumeMakerApi.Source.Dtos.Requests;

public class CompaniesRequestDto
{
    public required int ResumeId { get; set; }

    public required string CompanyName { get; set; }

    public required string GDPRClause { get; set; }

    public required bool ShowGDPRClause { get; set; }
}
