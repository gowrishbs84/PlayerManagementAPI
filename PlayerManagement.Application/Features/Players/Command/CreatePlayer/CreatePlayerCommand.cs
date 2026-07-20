using MediatR;
using PlayerManagement.Domain.Enum;

namespace PlayerManagement.Application.Features.Players.Commands.CreatePlayer;

public sealed record CreatePlayerCommand(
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
    DateOnly? TurnedProfessionalOn)
    : IRequest<Guid>;