using Microsoft.Data.SqlClient;
using System.Linq;
using PositionApi.Models;
using PositionApi.Infrastructure;




namespace PositionsApi.Services
{
    public class PositionService
    {
        private readonly string _connectionString;

        public PositionService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public List<Position> GetAll()
        {
            var positions = new List<Position>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT pos_name, pos_lat, pos_lon FROM positions ORDER BY pos_name";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    positions.Add(new Position
                    {
                        Name = reader.GetString(0),
                        Lat = reader.GetDouble(1),
                        Lon = reader.GetDouble(2)
                    });
                }
            }

            return positions;
        }

        public void Add(Position pos)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "INSERT INTO positions (pos_name, pos_lat, pos_lon) VALUES (@name, @lat, @lon)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", pos.Name);
                cmd.Parameters.AddWithValue("@lat", pos.Lat);
                cmd.Parameters.AddWithValue("@lon", pos.Lon);

                cmd.ExecuteNonQuery();
            }
        }

        public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;

            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) *
                    Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        public List<DistanceResult> GetDistances(string name)
        {
            var all = GetAll();

            var source = all.FirstOrDefault(x => x.Name == name);

            if (source == null)
                return new List<DistanceResult>();

            var result = new List<DistanceResult>();

            foreach (var pos in all)
            {
                if (pos.Name == name)
                    continue;

                var distance = CalculateDistance(
                    source.Lat, source.Lon,
                    pos.Lat, pos.Lon
                );

                result.Add(new DistanceResult
                {
                    Name = pos.Name,
                    DistanceKm = Math.Round(distance, 2)
                });
            }

            return result;
        }
    }
}