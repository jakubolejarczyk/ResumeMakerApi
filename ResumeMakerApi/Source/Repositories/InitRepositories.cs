namespace ResumeMakerApi.Source.Repositories;

public static class InitRepositories
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<CompaniesRepository>();
        builder.Services.AddScoped<EducationsRepository>();
        builder.Services.AddScoped<ExperienceDescriptionsRepository>();
        builder.Services.AddScoped<ExperiencesRepository>();
        builder.Services.AddScoped<LinksRepository>();
        builder.Services.AddScoped<ResumesRepository>();
        builder.Services.AddScoped<SkillCategoriesService>();
        builder.Services.AddScoped<SkillsRepository>();
        builder.Services.AddScoped<UsersRepository>();
    }
}
