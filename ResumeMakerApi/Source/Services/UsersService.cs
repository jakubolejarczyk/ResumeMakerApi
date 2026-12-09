using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;
using ResumeMakerApi.Source.Repositories;

namespace ResumeMakerApi.Source.Services;

public class UsersService(UsersRepository repository, UsersMapper mapper, AppDbContext context)
{
    public async Task<bool> Select(int userId)
    {
        var entities = await repository.ReadAll();
        if (entities is null)
        {
            return false;
        }
        foreach (var entity in entities)
        {
            entity.IsSelected = false;
            await repository.Update(entity.UserId, entity);
        }
        var entityById = await repository.ReadById(userId);
        if (entityById is null)
        {
            return false;
        }
        entityById.IsSelected = true;
        await repository.Update(entityById.UserId, entityById);
        return true;
    }

    public async Task<bool> Deselect(int userId)
    {
        var entityById = await repository.ReadById(userId);
        if (entityById is null)
        {
            return false;
        }
        entityById.IsSelected = false;
        await repository.Update(entityById.UserId, entityById);
        return true;
    }

    public async Task<bool> Create(UserRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        return await repository.Create(entity);
    }

    public async Task<List<UserResponseDto>> ReadAll()
    {
        var entities = await repository.ReadAll();
        if (entities is null)
        {
            return [];
        }
        return [.. entities.Select(mapper.MapEntityToResponseDto)];
    }

    public async Task<UserResponseDto?> ReadById(int userId)
    {
        var entity = await repository.ReadById(userId);
        if (entity is null)
        {
            return null;
        }
        return mapper.MapEntityToResponseDto(entity);
    }

    public async Task<bool> Update(int userId, UserRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        return await repository.Update(userId, entity);
    }

    public async Task<bool> Delete(int userId)
    {
        return await repository.Delete(userId);
    }

    public async Task<bool> MoveUp(int userId)
    {
        var nextUser = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (nextUser is null)
        {
            return false;
        }
        if (nextUser.Order == 0)
        {
            return false;
        }
        var prevOrder = nextUser.Order - 1;
        var prevUser = await context.Users.FirstOrDefaultAsync(user => user.Order == prevOrder);
        if (prevUser is null)
        {
            return false;
        }
        prevUser.Order = nextUser.Order;
        nextUser.Order = prevOrder;
        context.Users.Update(prevUser);
        context.Users.Update(nextUser);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveDown(int userId)
    {
        var prevUser = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (prevUser is null)
        {
            return false;
        }
        var lastUser = await context.Users.OrderByDescending(user => user.Order).FirstOrDefaultAsync();
        if (lastUser is null)
        {
            return false;
        }
        if (prevUser.Order == lastUser.Order)
        {
            return false;
        }
        var nextOrder = prevUser.Order + 1;
        var nextUser = await context.Users.FirstOrDefaultAsync(user => user.Order == nextOrder);
        if (nextUser is null)
        {
            return false;
        }
        nextUser.Order = prevUser.Order;
        prevUser.Order = nextOrder;
        context.Users.Update(prevUser);
        context.Users.Update(nextUser);
        await context.SaveChangesAsync();
        return true;
    }
}
