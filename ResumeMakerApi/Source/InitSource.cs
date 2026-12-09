using ResumeMakerApi.Source.Contexts;
using ResumeMakerApi.Source.Controllers;
using ResumeMakerApi.Source.Mappers;
using ResumeMakerApi.Source.Repositories;
using ResumeMakerApi.Source.Services;

namespace ResumeMakerApi.Source;

public static class InitSource
{
    public static void Init(WebApplicationBuilder builder)
    {
        InitContexts.Init(builder);
        InitControllers.Init(builder);
        InitMappers.Init(builder);
        InitRepositories.Init(builder);
        InitServices.Init(builder);
    }

    public static void Build(WebApplication app)
    {
        InitControllers.Build(app);
    }
}
