using PlayerManagement.Domain.Entities;

namespace PlayerManagement.Application.Common.Interfaces;

public interface IPlayerRepository
{
    Task AddAsync(
        Player player,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}