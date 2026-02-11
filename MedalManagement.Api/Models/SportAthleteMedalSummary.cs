namespace MedalManagement.Api.Models
{
    public class SportAthleteMedalSummary
    {
        public string Sport { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Country { get; set; } = null!;
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
    }
}
