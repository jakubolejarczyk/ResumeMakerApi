using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class ResumesService(AppDbContext context, ResumesMapper mapper)
{
    public async Task<bool> Select(int resumeId)
    {
        var currentResume = await context.Resumes.FirstOrDefaultAsync(resume => resume.ResumeId == resumeId);
        if (currentResume is null) return false;
        var entities = await context.Resumes
            .Where(resume => resume.UserId == currentResume.UserId)
            .ToListAsync();
        if (entities is null) return false;
        foreach (var entity in entities)
        {
            entity.IsSelected = entity.ResumeId == resumeId;
        }
        context.Resumes.UpdateRange(entities);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Deselect(int resumeId)
    {
        var entity = await context.Resumes.FirstOrDefaultAsync(resume => resume.ResumeId == resumeId);
        if (entity is null) return false;
        entity.IsSelected = false;
        context.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Create(ResumeRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        entity.IsSelected = false;
        var lastEntity = await context.Resumes
            .Where(resume => resume.UserId == requestDto.UserId)
            .OrderByDescending(resume => resume.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Resumes.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ResumeResponseDto>> ReadAll()
    {
        var entities = await context.Resumes
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var resumes = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return resumes;
    }

    public async Task<List<ResumeResponseDto>> ReadByParentId(int userId)
    {
        var entities = await context.Resumes
            .Where(resume => resume.UserId == userId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var resumes = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return resumes;
    }

    public async Task<ResumeResponseDto?> ReadById(int resumeId)
    {
        var entity = await context.Resumes.FirstOrDefaultAsync(resume => resume.UserId == resumeId);
        if (entity is null) return null;
        var resume = mapper.MapEntityToResponseDto(entity);
        return resume;
    }

    public async Task<bool> Update(int resumeId, ResumeRequestDto requestDto)
    {
        var entity = await context.Resumes.FirstOrDefaultAsync(resume => resume.ResumeId == resumeId);
        if (entity is null) return false;
        entity.UserId = requestDto.UserId;
        entity.Name = requestDto.Name;
        entity.JobTitle = requestDto.JobTitle;
        entity.Summary = requestDto.Summary;
        entity.UpdatedAt = DateTime.Now;
        context.Resumes.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int resumeId)
    {
        var entity = await context.Resumes.FirstOrDefaultAsync(resume => resume.ResumeId == resumeId);
        if (entity is null) return false;
        context.Resumes.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int resumeId)
    {
        var currEntity = await context.Resumes.FirstOrDefaultAsync(resume => resume.ResumeId == resumeId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.Resumes.FirstOrDefaultAsync(resume => resume.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.Resumes.Update(prevEntity);
        context.Resumes.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int resumeId)
    {
        var currEntity = await context.Resumes.FirstOrDefaultAsync(resume => resume.ResumeId == resumeId);
        if (currEntity is null) return false;
        var lastEntity = await context.Resumes
            .OrderByDescending(resume => resume.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.Resumes.FirstOrDefaultAsync(resume => resume.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.Resumes.Update(nextEntity);
        context.Resumes.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
