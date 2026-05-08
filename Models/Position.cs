namespace PositionsApi.Models
{
    public class Position
    {
        public string Name { get; set; } = string.Empty;
        public double Lat { get; set; }
        public double Lon { get; set; }
    }
}