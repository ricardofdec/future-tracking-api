namespace future_tracking_api.Models
{
    public class RouteModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<RoutePoint> Points { get; set; }
        public double? DistanceMeters { get; set; }
        public double? DurationSeconds { get; set; }
    }
}
