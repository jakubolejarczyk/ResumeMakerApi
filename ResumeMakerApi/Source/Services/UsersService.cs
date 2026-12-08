using ResumeMakerApi.Source.Entities;
using ResumeMakerApi.Source.Repositories;

namespace ResumeMakerApi.Source.Services;

public class UsersService(UsersRepository repository)
{
    public List<UserEntity> ReadAll()
    {
        return repository.ReadAll();
    }
}
