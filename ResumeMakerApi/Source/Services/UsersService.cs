using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;

namespace ResumeMakerApi.Source.Services;

public class UsersService(AppDbContext context, UsersMapper mapper)
{
    public async Task<bool> Select(int userId)
    {
        var entities = await context.Users.ToListAsync();
        if (entities is null) return false;
        foreach (var entity in entities)
        {
            entity.IsSelected = entity.UserId == userId;
        }
        context.Users.UpdateRange(entities);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Deselect(int userId)
    {
        var entity = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (entity is null) return false;
        entity.IsSelected = false;
        context.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Create(UserRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        if (entity is null) return false;
        entity.IsSelected = false;
        var lastEntity = await context.Users
            .OrderByDescending(user => user.Position)
            .FirstOrDefaultAsync();
        entity.Position = lastEntity is null ? 0 : lastEntity.Position + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Users.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<UserResponseDto>> ReadAll()
    {
        var entities = await context.Users
            .OrderBy(entity => entity.Position)
            .AsNoTracking()
            .ToListAsync();
        if (entities is null) return [];
        var users = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return users;
    }

    public async Task<UserResponseDto?> ReadById(int userId)
    {
        var entity = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (entity is null) return null;
        var user = mapper.MapEntityToResponseDto(entity);
        return user;
    }

    public async Task<bool> Update(int userId, UserRequestDto requestDto)
    {
        var entity = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (entity is null) return false;
        entity.FirstName = requestDto.FirstName;
        entity.LastName = requestDto.LastName;
        entity.Email = requestDto.Email;
        entity.PhoneNumber = requestDto.PhoneNumber;
        entity.City = requestDto.City;
        entity.Country = requestDto.Country;
        entity.UpdatedAt = DateTime.Now;
        context.Users.Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int userId)
    {
        var entity = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (entity is null) return false;
        context.Users.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveUp(int userId)
    {
        var currEntity = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (currEntity is null) return false;
        if (currEntity.Position == 0) return false;
        var prevPosition = currEntity.Position - 1;
        var prevEntity = await context.Users.FirstOrDefaultAsync(user => user.Position == prevPosition);
        if (prevEntity is null) return false;
        prevEntity.Position = currEntity.Position;
        currEntity.Position = prevPosition;
        context.Users.Update(prevEntity);
        context.Users.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int userId)
    {
        var currEntity = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (currEntity is null) return false;
        var lastEntity = await context.Users
            .OrderByDescending(user => user.Position)
            .FirstAsync();
        if (lastEntity is null) return false;
        var lastPosition = lastEntity.Position;
        if (currEntity.Position == lastPosition) return false;
        var nextPosition = currEntity.Position + 1;
        var nextEntity = await context.Users.FirstOrDefaultAsync(user => user.Position == nextPosition);
        if (nextEntity is null) return false;
        nextEntity.Position = currEntity.Position;
        currEntity.Position = nextPosition;
        context.Users.Update(nextEntity);
        context.Users.Update(currEntity);
        await context.SaveChangesAsync();
        return true;
    }
}
