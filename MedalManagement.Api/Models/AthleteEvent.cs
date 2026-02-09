namespace MedalManagement.Api.Models
{
    public class AthleteEvent
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string Sex { get; set; } = null!;
        public int? Age { get; set; }
        public int? Height { get; set; }
        public int? Weight { get; set; }
        public string Team { get; set; } = null!;
        public string NOC { get; set; } = null!;
        public string Games { get; set; } = null!;
        public int Year { get; set; }
        public string Season { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Sport { get; set; } = null!;
        public string Event { get; set; } = null!;
        public string? Medal { get; set; }
    }
}
