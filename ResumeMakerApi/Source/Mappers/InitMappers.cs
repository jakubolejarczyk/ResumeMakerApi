namespace ResumeMakerApi.Source.Mappers;

public static class InitMappers
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<EducationsMapper>();
        builder.Services.AddScoped<ExperienceDescriptionsMapper>();
        builder.Services.AddScoped<ExperiencesMapper>();
        builder.Services.AddScoped<LinksMapper>();
        builder.Services.AddScoped<ResumesMapper>();
        builder.Services.AddScoped<SkillCategoriesMapper>();
        builder.Services.AddScoped<SkillsMapper>();
        builder.Services.AddScoped<UsersMapper>();
    }
}
