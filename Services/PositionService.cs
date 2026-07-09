using System.Data;
using Microsoft.Data.SqlClient;
using PositionApi.Infrastructure;
using PositionApi.Models;

namespace PositionApi.Services;

public class PositionService : IPositionService
{
    private readonly string _connectionString;
    private readonly ILogger<PositionService> _logger;

    public PositionService(IConfiguration config, ILogger<PositionService> logger)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        _logger = logger;
    }

    public async Task<IReadOnlyList<Position>> GetAllAsync(CancellationToken ct)
    {
        var positions = new List<Position>();

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        const string sql = "SELECT pos_name, pos_lat, pos_lon FROM positions ORDER BY pos_name";
        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            positions.Add(new Position
            {
                Name = reader.GetString(0),
                Lat = reader.GetDouble(1),
                Lon = reader.GetDouble(2)
            });
        }

        return positions;
    }

    public async Task<bool> AddAsync(Position position, CancellationToken ct)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        if (await ExistsAsync(conn, position.Name, ct))
        {
            _logger.LogWarning("Rejected duplicate position {Name}", position.Name);
            return false;
        }

        const string sql = "INSERT INTO positions (pos_name, pos_lat, pos_lon) VALUES (@name, @lat, @lon)";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 64).Value = position.Name;
        cmd.Parameters.Add("@lat", SqlDbType.Float).Value = position.Lat;
        cmd.Parameters.Add("@lon", SqlDbType.Float).Value = position.Lon;

        try
        {
            await cmd.ExecuteNonQueryAsync(ct);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
 
            _logger.LogWarning("Duplicate position {Name} caught at insert time", position.Name);
            return false;
        }

        _logger.LogInformation("Inserted position {Name}", position.Name);
        return true;
    }

    public async Task<IReadOnlyList<DistanceResult>?> GetDistancesAsync(string name, CancellationToken ct)
    {
        var all = await GetAllAsync(ct);

        var source = all.FirstOrDefault(p =>
            string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

        if (source is null)
            return null; // controller turns this into a 404

        return all
            .Where(p => !string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
            .Select(p => new DistanceResult
            {
                Name = p.Name,
                DistanceKm = Math.Round(
                    GeoCalculator.DistanceKm(source.Lat, source.Lon, p.Lat, p.Lon), 2)
            })
            .ToList();
    }

    private static async Task<bool> ExistsAsync(SqlConnection conn, string name, CancellationToken ct)
    {
        const string sql = "SELECT COUNT(1) FROM positions WHERE pos_name = @name";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 64).Value = name;

        var count = (int)(await cmd.ExecuteScalarAsync(ct))!;
        return count > 0;
    }

   
}