using Microsoft.AspNetCore.Mvc;
using NathanPortfolio.CustomServices;
using NathanPortfolio.Models;

namespace NathanPortfolio.Controllers
{
    public class ProjectsController(
        IGitHubService gitHubService,
        IItchService itchService,
        ILogger<ProjectsController> logger) : Controller
    {
        private readonly IGitHubService _gitHubService = gitHubService;
        private readonly IItchService _itchService = itchService;
        private readonly ILogger<ProjectsController> _logger = logger;

        // Games that live here rather than on itch.io (web apps, not downloadable builds).
        // Shown ahead of the itch.io feed, and shown even if the itch.io API call fails.
        private static readonly List<ItchGame> FeaturedWebGames =
        [
            new ItchGame
            {
                Title = "Headbands",
                Url = "https://headbands.onrender.com",
                CoverUrl = "/shared/games/headbands-cover.svg",
                ShortText = "An online party game where everyone can see the card on your head except you.",
                PublishedAt = new DateTimeOffset(2026, 9, 19, 0, 0, 0, TimeSpan.Zero)
            }
        ];

        // Shipped apps and tools that aren't games, newest first.
        private static readonly List<FeaturedProject> FeaturedProjects =
        [
            new FeaturedProject
            {
                Title = "Stack?",
                Kind = "Discord bot",
                CoverUrl = "/shared/bots/stack-bot-cover.png",
                ShortText = "Gets a group together for a game. One /stack command posts a panel with In, Tentative and Out buttons that stays at the bottom of the channel, with a reserve line and a temporary role for the group.",
                PublishedAt = new DateTimeOffset(2026, 12, 15, 0, 0, 0, TimeSpan.Zero),
                Links =
                [
                    new ProjectLink { Label = "Add to Discord", Url = "https://discord.com/oauth2/authorize?client_id=1582494582581493812", AriaLabel = "Add Stack? to a Discord server" },
                    new ProjectLink { Label = "Source", Url = "https://github.com/Nathan-Carpenter-Git/stack-bot", AriaLabel = "Stack? source code on GitHub", Quiet = true }
                ]
            },
            new FeaturedProject
            {
                Title = "no-spoil",
                Kind = "Browser extension",
                CoverUrl = "/shared/extensions/no-spoil-cover.png",
                ShortText = "Hides video lengths, progress bars and chapters on YouTube, so the length of a video can't spoil how it ends. Open source, with no data collection.",
                PublishedAt = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero),
                Links =
                [
                    new ProjectLink { Label = "Chrome", Url = "https://chromewebstore.google.com/detail/no-spoil/hdedjeoaipopbgcpckjjfjgkjbfilidm", AriaLabel = "no-spoil on the Chrome Web Store" },
                    new ProjectLink { Label = "Firefox", Url = "https://addons.mozilla.org/en-US/firefox/addon/no-spoil/", AriaLabel = "no-spoil on Firefox Add-ons" },
                    new ProjectLink { Label = "Source", Url = "https://github.com/Nathan-Carpenter-Git/no-spoil", AriaLabel = "no-spoil source code on GitHub", Quiet = true }
                ]
            }
        ];

        public async Task<IActionResult> Index()
        {
            var reposTask = LoadReposAsync();
            var gamesTask = LoadGamesAsync();
            await Task.WhenAll(reposTask, gamesTask);

            var (repos, gitHubAvailable) = reposTask.Result;
            var (games, itchAvailable) = gamesTask.Result;

            var model = new ProjectsViewModel
            {
                PinnedRepos = repos,
                GitHubAvailable = gitHubAvailable,
                FeaturedProjects = FeaturedProjects,
                RecentGames = games,
                ItchAvailable = itchAvailable
            };

            return View(model);
        }

        private async Task<(List<GitHubRepo>, bool)> LoadReposAsync()
        {
            try
            {
                return (await _gitHubService.GetPinnedReposAsync(), true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load pinned GitHub repos.");
                return ([], false);
            }
        }

        private async Task<(List<ItchGame>, bool)> LoadGamesAsync()
        {
            try
            {
                var itchGames = await _itchService.GetRecentGamesAsync(3);
                return ([.. FeaturedWebGames, .. itchGames], true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load recent itch.io games.");
                return (FeaturedWebGames.Count > 0 ? (FeaturedWebGames, true) : ([], false));
            }
        }
    }
}
