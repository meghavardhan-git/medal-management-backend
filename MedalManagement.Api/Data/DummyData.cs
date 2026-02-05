using MedalManagement.Api.Models;

namespace MedalManagement.Api.Data
{
    public static class DummyData
    {
        public static List<Country> Countries = new()
    {
        new Country { Code="USA", Name="United States", Gold=39, Silver=41, Bronze=33 },
        new Country { Code="IND", Name="India", Gold=7, Silver=9, Bronze=11 },
        new Country { Code="CHN", Name="China", Gold=38, Silver=32, Bronze=18 }
    };
        public static List<Sport> Sports = new()
{
    new Sport { Name = "Athletics", Countries = new() { "USA", "IND", "CHN" } },
    new Sport { Name = "Swimming", Countries = new() { "USA", "AUS" } },
    new Sport { Name = "Badminton", Countries = new() { "IND", "CHN" } }
};

    }

}
