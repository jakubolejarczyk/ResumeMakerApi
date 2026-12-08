namespace ResumeMakerApi.Source.Services;

public class ResumesService
{
    public async Task<string> ReadAll()
    {
        return await Task.FromResult("ResumesService");
    }
}
