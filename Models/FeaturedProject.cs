namespace NathanPortfolio.Models
{
    /// <summary>A shipped app or tool shown on the Projects page, such as a browser extension or a Discord bot.</summary>
    public class FeaturedProject
    {
        public string Title { get; set; } = string.Empty;

        /// <summary>What kind of project it is, shown as a tag on the card, e.g. "Browser extension".</summary>
        public string Kind { get; set; } = string.Empty;

        public string? CoverUrl { get; set; }
        public string ShortText { get; set; } = string.Empty;
        public DateTimeOffset? PublishedAt { get; set; }
        public List<ProjectLink> Links { get; set; } = [];
    }

    public class ProjectLink
    {
        public string Label { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        /// <summary>Read by screen readers in place of the short label, e.g. "no-spoil on the Chrome Web Store".</summary>
        public string AriaLabel { get; set; } = string.Empty;

        /// <summary>A secondary link, drawn in muted colors next to the main ones.</summary>
        public bool Quiet { get; set; }
    }
}
