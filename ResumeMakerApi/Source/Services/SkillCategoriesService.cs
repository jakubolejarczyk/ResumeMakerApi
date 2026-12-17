using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class SkillCategoriesService(AppDbContext context, SkillCategoriesMapper mapper)
{
    public async Task<bool> Create(SkillCategoryRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        var lastEntity = await context.SkillCategories
            .Where(skillCategory => skillCategory.ResumeId == entity.ResumeId)
            .OrderByDescending(skillCategory => skillCategory.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.SkillCategories.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<SkillCategoryResponseDto>> ReadAll()
    {
        var entities = await context.SkillCategories
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var skillCategories = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return skillCategories;
    }

    public async Task<List<SkillCategoryResponseDto>> ReadByParentId(int resumeId)
    {
        var entities = await context.SkillCategories
            .Where(skillCategory => skillCategory.ResumeId == resumeId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var skillCategories = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return skillCategories;
    }

    public async Task<SkillCategoryResponseDto?> ReadById(int skillCategoryId)
    {
        var entity = await context.SkillCategories.FirstOrDefaultAsync(skillCategory => skillCategory.SkillCategoryId == skillCategoryId);
        if (entity is null) return null;
        var skillCategory = mapper.MapEntityToResponseDto(entity);
        return skillCategory;
    }

    public async Task<bool> Update(int skillCategoryId, SkillCategoryRequestDto requestDto)
    {
        var entity = await context.SkillCategories.FirstOrDefaultAsync(skillCategory => skillCategory.SkillCategoryId == skillCategoryId);
        if (entity is null) return false;
        entity.ResumeId = requestDto.ResumeId;
        entity.Name = requestDto.Name;
        entity.UpdatedAt = DateTime.Now;
        context.SkillCategories.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int skillCategoryId)
    {
        var entity = await context.SkillCategories.FirstOrDefaultAsync(skillCategory => skillCategory.SkillCategoryId == skillCategoryId);
        if (entity is null) return false;
        context.SkillCategories.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int skillCategoryId)
    {
        var currEntity = await context.SkillCategories.FirstOrDefaultAsync(skillCategory => skillCategory.SkillCategoryId == skillCategoryId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.SkillCategories.FirstOrDefaultAsync(skillCategory => skillCategory.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.SkillCategories.Update(prevEntity);
        context.SkillCategories.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int skillCategoryuId)
    {
        var currEntity = await context.SkillCategories.FirstOrDefaultAsync(skillCategory => skillCategory.SkillCategoryId == skillCategoryuId);
        if (currEntity is null) return false;
        var lastEntity = await context.SkillCategories
            .OrderByDescending(skillCategory => skillCategory.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.SkillCategories.FirstOrDefaultAsync(skillCateogry => skillCateogry.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.SkillCategories.Update(nextEntity);
        context.SkillCategories.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
