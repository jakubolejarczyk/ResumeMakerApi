using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Repositories;

public class UsersRepository(AppDbContext context)
{
    public async Task<bool> Create(UserEntity entity)
    {
        entity.IsSelected = false;
        var lastUser = await context.Users
            .OrderBy(user => user.Order)
            .LastOrDefaultAsync();
        entity.Order = lastUser is null ? 0 : lastUser.Order + 1;
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await context.Users.AddAsync(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<UserEntity>> ReadAll()
    {
        var users = await context.Users.OrderBy(user => user.Order).ToListAsync();
        if (users is null)
        {
            return [];
        }
        return users;
    }

    public async Task<UserEntity?> ReadById(int userId)
    {
        return await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
    }

    public async Task<bool> Update(int userId, UserEntity entity)
    {
        var userToUpdate = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (userToUpdate is null)
        {
            return false;
        }
        userToUpdate.FirstName = entity.FirstName;
        userToUpdate.LastName = entity.LastName;
        userToUpdate.Email = entity.Email;
        userToUpdate.PhoneNumber = entity.PhoneNumber;
        userToUpdate.City = entity.City;
        userToUpdate.Country = entity.Country;
        userToUpdate.IsSelected = entity.IsSelected;
        userToUpdate.Order = entity.Order;
        userToUpdate.UpdatedAt = DateTime.Now;
        context.Users.Update(userToUpdate);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int userId)
    {
        var userToDelete = await context.Users.FirstOrDefaultAsync(user => user.UserId == userId);
        if (userToDelete is null)
        {
            return false;
        }
        context.Users.Remove(userToDelete);
        await context.SaveChangesAsync();
        return true;
    }
}
