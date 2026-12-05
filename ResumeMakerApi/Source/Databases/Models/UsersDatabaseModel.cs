namespace ResumeMakerApi.Source.Databases.Models;

public class UsersDatabaseModel
{
    public required int Id { get; set; }
    
    public required string FirstName { get; set; }
    
    public required string LastName { get; set; }
    
    public required string Email { get; set; }
    
    public required string PhoneNumber { get; set; }
    
    public required string City { get; set; }
    
    public required string Country { get; set; }
    
    public required int Order { get; set; }
    
    public required DateTime CreatedAt { get; set; }
    
    public required DateTime UpdatedAt { get; set; }
    
    public required ICollection<LinksDatabaseModel> Links { get; set; }

    public required ICollection<ResumesDatabaseModel> Resumes { get; set; }
}
