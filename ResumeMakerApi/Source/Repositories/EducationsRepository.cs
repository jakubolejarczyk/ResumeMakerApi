using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Repositories;

public class EducationsRepository(AppDbContext context)
{
    public void Create()
    {
        throw new NotImplementedException();
    }

    public async Task<List<EducationEntity>> ReadAll()
    {
        return await context.Educations
            .AsNoTracking()
            .ToListAsync();
    }

    public void ReadById()
    {
        throw new NotImplementedException();
    }

    public void ReadByParentId()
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
