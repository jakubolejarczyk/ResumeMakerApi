using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class SkillsService(AppDbContext context, SkillsMapper mapper)
{
    public async Task<bool> Create(SkillRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        var lastEntity = await context.Skills
            .Where(skill => skill.SkillCategoryId == entity.SkillCategoryId)
            .OrderByDescending(skill => skill.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Skills.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<SkillResponseDto>> ReadAll()
    {
        var entities = await context.Skills
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var skills = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return skills;
    }

    public async Task<List<SkillResponseDto>> ReadByParentId(int skillCategoryId)
    {
        var entities = await context.Skills
            .Where(skill => skill.SkillCategoryId == skillCategoryId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var skills = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return skills;
    }

    public async Task<SkillResponseDto?> ReadById(int skillId)
    {
        var entity = await context.Skills.FirstOrDefaultAsync(skill => skill.SkillId == skillId);
        if (entity is null) return null;
        var skill = mapper.MapEntityToResponseDto(entity);
        return skill;
    }

    public async Task<bool> Update(int skillId, SkillRequestDto requestDto)
    {
        var entity = await context.Skills.FirstOrDefaultAsync(skill => skill.SkillId == skillId);
        if (entity is null) return false;
        entity.SkillCategoryId = requestDto.SkillCategoryId;
        entity.Name = requestDto.Name;
        entity.UpdatedAt = DateTime.Now;
        context.Skills.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int skillId)
    {
        var entity = await context.Skills.FirstOrDefaultAsync(skill => skill.SkillId == skillId);
        if (entity is null) return false;
        context.Skills.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int skillId)
    {
        var currEntity = await context.Skills.FirstOrDefaultAsync(skill => skill.SkillId == skillId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.Skills.FirstOrDefaultAsync(skill => skill.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.Skills.Update(prevEntity);
        context.Skills.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int skillId)
    {
        var currEntity = await context.Skills.FirstOrDefaultAsync(skill => skill.SkillId == skillId);
        if (currEntity is null) return false;
        var lastEntity = await context.Skills
            .OrderByDescending(skill => skill.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.Skills.FirstOrDefaultAsync(skill => skill.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.Skills.Update(nextEntity);
        context.Skills.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
