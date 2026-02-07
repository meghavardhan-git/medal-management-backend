namespace MedalManagement.Api.Models
{
    public class MedalStat
    {
        public int Id { get; set; }   // optional if table has no ID
        public short Year { get; set; }
        public string Host_country { get; set; }
        public string Host_city { get; set; }
        public string Country_Name { get; set; }
        public string Country_Code { get; set; }
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
        public int Total_Medals { get; set; }
        public double Medal_Efficiency { get; set; }
        public string Host_Advantage { get; set; }
        public string continent { get; set; }
        public string Medal_Trend { get; set; }
        public string Most_Common_Medal { get; set; }
    }
}
