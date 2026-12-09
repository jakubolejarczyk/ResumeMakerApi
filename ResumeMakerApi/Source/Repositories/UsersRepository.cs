using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Repositories;

public class UsersRepository(AppDbContext context)
{
    public async Task<bool> Create(UserEntity entity)
    {
        entity.IsSelected = false;
        var lastUser = context.Users
            .OrderBy(user => user.Order)
            .LastOrDefault();
        entity.Order = lastUser is null ? 0 : lastUser.Order + 1;
        var now = DateTime.Now;
        entity.CreatedAt = now;
        entity.UpdatedAt = now;
        context.Users.Add(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<UserEntity>> ReadAll()
    {
        return await context.Users
            .OrderBy(user => user.Order)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<UserEntity> ReadById(int userId)
    {
        return await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
    }

    public void Update()
    {
        throw new NotImplementedException();
    }

    public async Task<bool> Delete(int userId)
    {
        var userToDelete = context.Users.FirstOrDefault(user => user.UserId == userId);
        if (userToDelete is null)
        {
            return false;
        }
        context.Users.Remove(userToDelete);
        await context.SaveChangesAsync();
        return true;
    }
}
