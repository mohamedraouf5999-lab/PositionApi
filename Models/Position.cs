using System.ComponentModel.DataAnnotations;

namespace PositionApi.Models;

public class Position
{
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(64, ErrorMessage = "Name cannot exceed 64 characters.")]
    public string Name { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    public double Lat { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    public double Lon { get; set; }
}