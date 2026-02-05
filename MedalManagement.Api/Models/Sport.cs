namespace MedalManagement.Api.Models
{
    // DTO only — not mapped by EF in current shape.
    public class Sport
    {
        public string Name { get; set; } = null!;
        public List<string> Countries { get; set; } = new();
    }
}