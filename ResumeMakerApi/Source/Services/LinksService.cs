using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class LinksService(AppDbContext context, LinksMapper mapper)
{
    public async Task<bool> Create(LinkRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        var lastEntity = await context.Links
            .Where(link => link.UserId == entity.UserId)
            .OrderByDescending(link => link.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Links.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<LinkResponseDto>> ReadAll()
    {
        var entities = await context.Links
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var links = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return links;
    }

    public async Task<List<LinkResponseDto>> ReadByParentId(int userId)
    {
        var entities = await context.Links
            .Where(link => link.UserId == userId)
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var links = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return links;
    }

    public async Task<LinkResponseDto?> ReadById(int linkId)
    {
        var entity = await context.Links.FirstOrDefaultAsync(link => link.LinkId == linkId);
        if (entity is null) return null;
        var link = mapper.MapEntityToResponseDto(entity);
        return link;
    }

    public async Task<bool> Update(int linkId, LinkRequestDto requestDto)
    {
        var entity = await context.Links.FirstOrDefaultAsync(link => link.LinkId == linkId);
        if (entity is null) return false;
        entity.UserId = requestDto.UserId;
        entity.Name = requestDto.Name;
        entity.Url = requestDto.Url;
        entity.IsVisible = requestDto.IsVisible;
        entity.UpdatedAt = DateTime.Now;
        context.Links.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int linkId)
    {
        var entity = await context.Links.FirstOrDefaultAsync(user => user.LinkId == linkId);
        if (entity is null) return false;
        context.Links.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int linkId)
    {
        var currEntity = await context.Links.FirstOrDefaultAsync(user => user.LinkId == linkId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.Links.FirstOrDefaultAsync(link => link.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.Links.Update(prevEntity);
        context.Links.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int linkId)
    {
        var currEntity = await context.Links.FirstOrDefaultAsync(link => link.LinkId == linkId);
        if (currEntity is null) return false;
        var lastEntity = await context.Links
            .OrderByDescending(link => link.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.Links.FirstOrDefaultAsync(link => link.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.Links.Update(nextEntity);
        context.Links.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
