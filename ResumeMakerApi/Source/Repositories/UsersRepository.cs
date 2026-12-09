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

    public List<UserEntity> ReadAll()
    {
        throw new NotImplementedException();
    }

    public void ReadById()
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        throw new NotImplementedException();
    }

    public void Delete()
    {
        throw new NotImplementedException();
    }
}
