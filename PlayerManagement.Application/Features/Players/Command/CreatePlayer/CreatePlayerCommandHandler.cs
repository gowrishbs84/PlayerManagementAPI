using MediatR;
using PlayerManagement.Application.Common.Interfaces;
using PlayerManagement.Application.Features.Players.Commands.CreatePlayer;
using PlayerManagement.Domain.Entities;
using contractGender = PlayerManagement.Contracts.Enum;
using domainGender = PlayerManagement.Domain.Enum;

namespace PlayerManagement.Application.Players.Commands.CreatePlayer;

public sealed class CreatePlayerCommandHandler
    : IRequestHandler<CreatePlayerCommand, Guid>
{
    private readonly IPlayerRepository _repository;

    public CreatePlayerCommandHandler(IPlayerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreatePlayerCommand request,
        CancellationToken cancellationToken)
    {
        

        var player = Player.Create(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Gender,
            request.Country,
            request.Ranking,
            request.Email,
            request.PhoneNumber,
            request.HeightCm,
            request.WeightKg,
            request.TurnedProfessionalOn);

        await _repository.AddAsync(player, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        return player.Id;
    }
}