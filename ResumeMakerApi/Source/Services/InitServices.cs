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
        builder.Services.AddScoped<ExperienceDescriptionsService>();
        builder.Services.AddScoped<CompaniesService>();
    }

    public static void Build(WebApplication app)
    {
    }
}
