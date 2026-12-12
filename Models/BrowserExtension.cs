namespace NathanPortfolio.Models
{
    public class BrowserExtension
    {
        public string Title { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public string ShortText { get; set; } = string.Empty;
        public DateTimeOffset? PublishedAt { get; set; }
        public string? ChromeUrl { get; set; }
        public string? FirefoxUrl { get; set; }
        public string? SourceUrl { get; set; }
    }
}
