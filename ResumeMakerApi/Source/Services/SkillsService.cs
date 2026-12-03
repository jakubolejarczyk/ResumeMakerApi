using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;

namespace ResumeMakerApi.Source.Services;

public class SkillsService
{
    public ActionResponseDto Select(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The skill with id {id} has been selected."
        };
    }

    public ActionResponseDto Deselect(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The skill with id {id} has been deselected."
        };
    }

    public ActionResponseDto Create(SkillsRequestDto skillsRequestDto)
    {
        return new ActionResponseDto()
        {
            Message = "The skill has been created."
        };
    }

    public PayloadResponseDto<List<SkillsResponseDto>> ReadByParentId(int parentId)
    {
        var skills = new List<SkillsResponseDto>()
        {
            new()
            {
                Id = 0,
                ResumeId = 0,
                Category = "Programming",
                Skill = "C#",
                Order = 0
            },
            new()
            {
                Id = 1,
                ResumeId = 0,
                Category = "Programming",
                Skill = "Java",
                Order = 1
            }
        };
        return new PayloadResponseDto<List<SkillsResponseDto>>()
        {
            Message = "The skills have been read by the parent id.",
            Payload = skills
        };
    }

    public ActionResponseDto Update(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The skill with id {id} has been updated."
        };
    }

    public ActionResponseDto Delete(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The skill with id {id} has been deleted."
        };
    }

    public ActionResponseDto MoveUp(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The skill with id {id} has been moved up."
        };
    }

    public ActionResponseDto MoveDown(int id)
    {
        return new ActionResponseDto()
        {
            Message = $"The skill with id {id} has been moved down."
        };
    }
}
