namespace ResumeMakerApi.Source.Dtos.Requests;

public class UsersRequestDto
{
    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public required string CountryCode { get; set; }

    public required string NationalNumber { get; set; }

    public required string City { get; set; }

    public required string Country { get; set; }
}
