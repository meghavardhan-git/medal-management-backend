namespace MedalManagement.Api.Models
{
    public class Athlete
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Sport { get; set; } = null!;

        // This matches: athlete.country in React
        public string Country { get; set; } = null!;

        // This matches: athlete.image in React
        public string Image { get; set; } = null!;
    }
}

