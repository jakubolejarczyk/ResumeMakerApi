namespace ResumeMakerApi.Source.Services;

public static class InitServices
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<CompaniesService>();
        builder.Services.AddScoped<EducationsService>();
        builder.Services.AddScoped<ExperienceDescriptionsService>();
        builder.Services.AddScoped<ExperiencesService>();
        builder.Services.AddScoped<LinksService>();
        builder.Services.AddScoped<ResumesService>();
        builder.Services.AddScoped<SkillCategoriesService>();
        builder.Services.AddScoped<SkillsService>();
        builder.Services.AddScoped<UsersService>();
    }
}
