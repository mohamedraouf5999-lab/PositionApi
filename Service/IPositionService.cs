using PositionApi.Models;

namespace PositionApi.Services;

public interface IPositionService
{
    Task<IReadOnlyList<Position>> GetAllAsync(CancellationToken ct);

    // Returns false if a position with the same name already exists.
    Task<bool> AddAsync(Position position, CancellationToken ct);

    // Returns null if the source position name is not found.
    Task<IReadOnlyList<DistanceResult>> GetDistancesAsync(string name, CancellationToken ct);
}
