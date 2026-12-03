namespace ResumeMakerApi.Source.Controllers;

public static class Controllers
{
    public static void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
    }

    public static void Build(WebApplication app)
    {
        app.MapControllers();
    }
}
