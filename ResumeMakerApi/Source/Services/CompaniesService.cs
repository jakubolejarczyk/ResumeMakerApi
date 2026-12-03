using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class CompaniesService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The company with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The company with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(CompaniesRequestDto companiesRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The company has been created."
        };
    }

    public PayloadResponseDto<List<CompaniesResponseDto>> ReadByParentId(int parentId)
    {
        var companies = new List<CompaniesResponseDto>()
        {
            new()
            {
                Id = 0,
                ResumeId = 0,
                CompanyName = "Example Company",
                GDPRClause = "GDPR clause for Example Company",
                ShowGDPRClause = true,
                Order = 0
            }
        };
        return new PayloadResponseDto<List<CompaniesResponseDto>>()
        {
            Message = "The companies have been read by the parent id.",
            Payload = companies
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The company with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The company with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The company with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The company with id {id} has been moved down."
        };
    }
}
