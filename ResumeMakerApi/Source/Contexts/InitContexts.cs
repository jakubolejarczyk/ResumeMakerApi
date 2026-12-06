using Microsoft.EntityFrameworkCore;

namespace ResumeMakerApi.Source.Contexts;

public static class InitContexts
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
    }
}
