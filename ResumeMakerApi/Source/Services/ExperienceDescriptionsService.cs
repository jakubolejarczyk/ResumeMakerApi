using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class ExperienceDescriptionsService(AppDbContext context, ExperienceDescriptionsMapper mapper)
{
    public async Task<bool> Create(ExperienceDescriptionRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        var lastEntity = await context.ExperienceDescriptions
            .Where(experienceDescription => experienceDescription.ExperienceDescriptionId == entity.ExperienceDescriptionId)
            .OrderByDescending(experienceDescription => experienceDescription.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.ExperienceDescriptions.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ExperienceDescriptionResponseDto>> ReadAll()
    {
        var entities = await context.ExperienceDescriptions
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var experienceDescriptions = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return experienceDescriptions;
    }

    public async Task<List<ExperienceDescriptionResponseDto>> ReadByParentId(int experienceId)
    {
        var entities = await context.ExperienceDescriptions
            .Where(experienceDescription => experienceDescription.ExperienceId == experienceId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var experienceDescriptions = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return experienceDescriptions;
    }

    public async Task<ExperienceDescriptionResponseDto?> ReadById(int experienceDescriptionId)
    {
        var entity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.ExperienceDescriptionId == experienceDescriptionId);
        if (entity is null) return null;
        var experienceDescription = mapper.MapEntityToResponseDto(entity);
        return experienceDescription;
    }

    public async Task<bool> Update(int experienceDescriptionId, ExperienceDescriptionRequestDto requestDto)
    {
        var entity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.ExperienceDescriptionId == experienceDescriptionId);
        if (entity is null) return false;
        entity.ExperienceId = requestDto.ExperienceId;
        entity.Description = requestDto.Description;
        entity.UpdatedAt = DateTime.Now;
        context.ExperienceDescriptions.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int experienceDescriptionId)
    {
        var entity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.ExperienceDescriptionId == experienceDescriptionId);
        if (entity is null) return false;
        context.ExperienceDescriptions.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int experienceDescriptionId)
    {
        var currEntity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.ExperienceDescriptionId == experienceDescriptionId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.ExperienceDescriptions.Update(prevEntity);
        context.ExperienceDescriptions.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int experienceDescriptionId)
    {
        var currEntity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.ExperienceDescriptionId == experienceDescriptionId);
        if (currEntity is null) return false;
        var lastEntity = await context.ExperienceDescriptions
            .OrderByDescending(experienceDescription => experienceDescription.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.ExperienceDescriptions.FirstOrDefaultAsync(experienceDescription => experienceDescription.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.ExperienceDescriptions.Update(nextEntity);
        context.ExperienceDescriptions.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
