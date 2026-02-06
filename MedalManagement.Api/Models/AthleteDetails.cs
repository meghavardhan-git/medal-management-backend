namespace MedalManagement.Api.Models
{
    // DTO – used only for Athlete Details screen
    public class AthleteDetails
    {
        public string Name { get; set; } = null!;
        public string Sport { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Image { get; set; } = null!;

        public MedalSummary Medals { get; set; } = new();
        public string Highlight { get; set; } = null!;
    }

    public class MedalSummary
    {
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
    }
}

