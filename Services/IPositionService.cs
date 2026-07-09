using PositionApi.Models;

namespace PositionApi.Services;

public interface IPositionService
{
    Task<IReadOnlyList<Position>> GetAllAsync(CancellationToken ct);

    Task<bool> AddAsync(Position position, CancellationToken ct);

Task<IReadOnlyList<DistanceResult>?> GetDistancesAsync(string name, CancellationToken ct);
}
