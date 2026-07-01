using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace PositionApi.Models;

public class DistanceResult
{
    public string Name { get; set; } = string.Empty;

    // The brief's example response uses "distance_km", so map the JSON name explicitly.
    [JsonPropertyName("distance_km")]
    public double DistanceKm { get; set; }
}