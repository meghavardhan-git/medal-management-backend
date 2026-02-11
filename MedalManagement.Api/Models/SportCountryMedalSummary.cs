namespace MedalManagement.Api.Models
{
    public class SportCountryMedalSummary
    {
        public string Sport { get; set; } = null!;
        public string NOC { get; set; } = null!;
        public string Country { get; set; } = null!;
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
    }
}
