namespace ResumeMakerApi.Source.Services;

public static class InitServices
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<UsersService>();
        builder.Services.AddScoped<ResumesService>();
        builder.Services.AddScoped<EducationsService>();
        builder.Services.AddScoped<SkillsService>();
        builder.Services.AddScoped<LinksService>();
        builder.Services.AddScoped<ExperiencesService>();
    }

    public static void Build(WebApplication app)
    {
    }
}
