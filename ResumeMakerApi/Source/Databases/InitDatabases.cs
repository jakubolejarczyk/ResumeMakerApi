using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Databases.Contexts;

namespace ResumeMakerApi.Source.Databases;

public static class InitDatabases
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<DatabaseContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
    }
}
