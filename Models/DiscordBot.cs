namespace NathanPortfolio.Models
{
    public class DiscordBot
    {
        public string Title { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public string ShortText { get; set; } = string.Empty;
        public DateTimeOffset? PublishedAt { get; set; }
        public string? SourceUrl { get; set; }
    }
}
