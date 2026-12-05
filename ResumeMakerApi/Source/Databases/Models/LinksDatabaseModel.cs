namespace ResumeMakerApi.Source.Databases.Models;

public class LinksDatabaseModel
{
    public required int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Url { get; set; }

    public required bool IsActive { get; set; }

    public required int Order { get; set; }
    
    public required DateTime CreatedAt { get; set; }
    
    public required DateTime UpdatedAt { get; set; }

    public required int UserId { get; set; }

    public required UsersDatabaseModel User { get; set; }
}
