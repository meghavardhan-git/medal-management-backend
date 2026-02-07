namespace MedalManagement.Api.Models
{
    public class Athlete
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Sport { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string Image { get; set; } = null!;

        // Medal counts (NEW)
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
    }
}
