namespace ResumeMakerApi.Source.Services;

public static class InitServices
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<UsersService>();
    }

    public static void Build(WebApplication app)
    {
    }
}
