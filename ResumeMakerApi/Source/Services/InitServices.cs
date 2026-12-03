namespace ResumeMakerApi.Source.Services;

public static class InitServices
{
    public static void Init(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
    }

    public static void Build(WebApplication app)
    {
        app.MapControllers();
    }
}
