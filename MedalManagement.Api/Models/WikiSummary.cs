namespace MedalManagement.Api.Models
{
    public class WikiSummary
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Extract { get; set; }
        public WikiThumbnail? Thumbnail { get; set; }
        public WikiContentUrls? Content_Urls { get; set; }
    }

    public class WikiThumbnail
    {
        public string? Source { get; set; }
    }

    public class WikiContentUrls
    {
        public WikiPage? Desktop { get; set; }
    }

    public class WikiPage
    {
        public string? Page { get; set; }
    }

}
