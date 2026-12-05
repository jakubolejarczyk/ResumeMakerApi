using ResumeMakerApi.Source.Controllers;
using ResumeMakerApi.Source.Databases;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source;

public static class InitSource
{
    public static void Init(WebApplicationBuilder builder)
    {
        InitControllers.Init(builder);
        InitDatabases.Init(builder);
        InitServices.Init(builder);
    }

    public static void Build(WebApplication app)
    {
        InitControllers.Build(app);
        InitServices.Build(app);
    }
}
