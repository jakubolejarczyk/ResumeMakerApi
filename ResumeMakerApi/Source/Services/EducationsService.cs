using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class EducationsService(AppDbContext context, EducationsMapper mapper)
{
    public async Task<bool> Create(EducationRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        var lastEntity = await context.Educations
            .Where(education => education.ResumeId == entity.ResumeId)
            .OrderByDescending(education => education.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Educations.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<EducationResponseDto>> ReadAll()
    {
        var entities = await context.Educations
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var educations = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return educations;
    }

    public async Task<List<EducationResponseDto>> ReadByParentId(int resumeId)
    {
        var entities = await context.Educations
            .Where(education => education.ResumeId == resumeId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var educations = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return educations;
    }

    public async Task<EducationResponseDto?> ReadById(int educationId)
    {
        var entity = await context.Educations.FirstOrDefaultAsync(education => education.EducationId == educationId);
        if (entity is null) return null;
        var education = mapper.MapEntityToResponseDto(entity);
        return education;
    }

    public async Task<bool> Update(int educationId, EducationRequestDto requestDto)
    {
        var entity = await context.Educations.FirstOrDefaultAsync(education => education.EducationId == educationId);
        if (entity is null) return false;
        entity.ResumeId = requestDto.ResumeId;
        entity.InstitutionName = requestDto.InstitutionName;
        entity.FieldOfStudy = requestDto.FieldOfStudy;
        entity.Degree = requestDto.Degree;
        entity.StartYear = requestDto.StartYear;
        entity.EndYear = requestDto.EndYear;
        entity.UpdatedAt = DateTime.Now;
        context.Educations.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int educationId)
    {
        var entity = await context.Educations.FirstOrDefaultAsync(education => education.EducationId == educationId);
        if (entity is null) return false;
        context.Educations.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int educationId)
    {
        var currEntity = await context.Educations.FirstOrDefaultAsync(education => education.EducationId == educationId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.Educations.FirstOrDefaultAsync(education => education.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.Educations.Update(prevEntity);
        context.Educations.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int educationId)
    {
        var currEntity = await context.Educations.FirstOrDefaultAsync(education => education.EducationId == educationId);
        if (currEntity is null) return false;
        var lastEntity = await context.Educations
            .OrderByDescending(education => education.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.Educations.FirstOrDefaultAsync(education => education.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.Educations.Update(nextEntity);
        context.Educations.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
