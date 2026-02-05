namespace MedalManagement.Api.Models
{
    public class Country
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
    }
}