namespace ResumeMakerApi.Source.Dtos.Responses;

public class UsersResponseDto
{
    public required int Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public required string CountryCode { get; set; }

    public required string NationalNumber { get; set; }

    public required string City { get; set; }

    public required string Country { get; set; }

    public required int Order { get; set; }

    public required bool IsSelected { get; set; }
}
