using PlayerManagement.Contracts.Enum;
using System.Reflection;


namespace PlayerManagement.Contracts.Requests
{
    public sealed record CreatePlayerRequest(
        string FirstName,
        string LastName,
        DateOnly DateOfBirth,
        Gender Gender,
        string Country,
        int Ranking,
        string Email,
        string? PhoneNumber,
        decimal? HeightCm,
        decimal? WeightKg,
        DateOnly? TurnedProfessionalOn);
}