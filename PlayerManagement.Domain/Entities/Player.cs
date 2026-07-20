using PlayerManagement.Domain.Common;
using PlayerManagement.Domain.Enum;

namespace PlayerManagement.Domain.Entities;

public sealed class Player : AuditableEntity
{
    private Player()
    {
        // Required by EF Core.
    }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public DateOnly DateOfBirth { get; private set; }

    public Gender Gender { get; private set; }

    public string Country { get; private set; } = string.Empty;

    public int Ranking { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string? PhoneNumber { get; private set; }

    public decimal? HeightCm { get; private set; }

    public decimal? WeightKg { get; private set; }

    public DateOnly? TurnedProfessionalOn { get; private set; }

    public static Player Create(
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        Gender gender,
        string country,
        int ranking,
        string email,
        string? phoneNumber,
        decimal? heightCm,
        decimal? weightKg,
        DateOnly? turnedProfessionalOn)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException(
                "First name is required.",
                nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException(
                "Last name is required.",
                nameof(lastName));
        }

        if (ranking <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ranking),
                "Ranking must be greater than zero.");
        }

        if (turnedProfessionalOn.HasValue &&
            turnedProfessionalOn.Value < dateOfBirth)
        {
            throw new ArgumentException(
                "Professional date cannot be before date of birth.",
                nameof(turnedProfessionalOn));
        }

        return new Player
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            DateOfBirth = dateOfBirth,
            Gender = gender,
            Country = country.Trim(),
            Ranking = ranking,
            Email = email.Trim(),
            PhoneNumber = phoneNumber?.Trim(),
            HeightCm = heightCm,
            WeightKg = weightKg,
            TurnedProfessionalOn = turnedProfessionalOn
        };
    }
}