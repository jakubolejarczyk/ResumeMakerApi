using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class ExperiencesService(AppDbContext context, ExperiencesMapper mapper)
{
    public async Task<bool> Create(ExperienceRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        var lastEntity = await context.Experiences
            .Where(experience => experience.ExperienceId == entity.ExperienceId)
            .OrderByDescending(experience => experience.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Experiences.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ExperienceResponseDto>> ReadAll()
    {
        var entities = await context.Experiences
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var experiences = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return experiences;
    }

    public async Task<List<ExperienceResponseDto>> ReadByParentId(int resumeId)
    {
        var entities = await context.Experiences
            .Where(experience => experience.ResumeId == resumeId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var experiences = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return experiences;
    }

    public async Task<ExperienceResponseDto?> ReadById(int experienceId)
    {
        var entity = await context.Experiences.FirstOrDefaultAsync(experience => experience.ExperienceId == experienceId);
        if (entity is null) return null;
        var experience = mapper.MapEntityToResponseDto(entity);
        return experience;
    }

    public async Task<bool> Update(int experienceId, ExperienceRequestDto requestDto)
    {
        var entity = await context.Experiences.FirstOrDefaultAsync(experience => experience.ExperienceId == experienceId);
        if (entity is null) return false;
        entity.ResumeId = requestDto.ResumeId;
        entity.CompanyName = requestDto.CompanyName;
        entity.JobTitle = requestDto.JobTitle;
        entity.StartDate = requestDto.StartDate;
        entity.EndDate = requestDto.EndDate;
        entity.UpdatedAt = DateTime.Now;
        context.Experiences.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int experienceId)
    {
        var entity = await context.Experiences.FirstOrDefaultAsync(experience => experience.ExperienceId == experienceId);
        if (entity is null) return false;
        context.Experiences.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int experienceId)
    {
        var currEntity = await context.Experiences.FirstOrDefaultAsync(experience => experience.ExperienceId == experienceId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.Experiences.FirstOrDefaultAsync(experience => experience.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.Experiences.Update(prevEntity);
        context.Experiences.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int experienceId)
    {
        var currEntity = await context.Experiences.FirstOrDefaultAsync(experience => experience.ExperienceId == experienceId);
        if (currEntity is null) return false;
        var lastEntity = await context.Experiences
            .OrderByDescending(experience => experience.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.Experiences.FirstOrDefaultAsync(experience => experience.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.Experiences.Update(nextEntity);
        context.Experiences.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
