<h1 align="center">Nathan Carpenter · Portfolio</h1>

<p align="center">My personal site: résumé, projects, an AI that answers as me, and a game of tic tac toe you probably won't win.</p>

<p align="center">
  <a href="https://www.nathan-carpenter.org"><b>nathan-carpenter.org</b></a>
</p>

<p align="center">
  <a href="https://github.com/Nathan-Carpenter-Git/Nathan-Portfolio/actions/workflows/azure-deploy.yml"><img src="https://github.com/Nathan-Carpenter-Git/Nathan-Portfolio/actions/workflows/azure-deploy.yml/badge.svg" alt="Deploy to Azure App Service"></a>
  <img src="https://img.shields.io/badge/.NET-8-512bd4?logo=dotnet&logoColor=white" alt=".NET 8">
  <img src="https://img.shields.io/badge/ASP.NET_Core-MVC-512bd4" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/hosted_on-Azure_App_Service-0078d4?logo=microsoftazure&logoColor=white" alt="Hosted on Azure App Service">
</p>

<p align="center">
  <img src="docs/screenshots/home.png" height="360" alt="The home page: Nathan Carpenter's name and tagline beside an interactive terminal listing commands such as whoami, skills and resume">
  &nbsp;
  <img src="docs/screenshots/home-mobile.png" height="360" alt="The home page on a phone">
</p>

## Pages

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/projects.png" alt="The Apps and Tools section of the Projects page, with cards for the Stack? Discord bot and the no-spoil browser extension"></td>
    <td width="50%"><img src="docs/screenshots/talk-to-me.png" alt="The Talk To Me page, answering a question about certifications"></td>
  </tr>
  <tr>
    <td><b>Projects:</b> pinned GitHub repositories, apps and tools, and the latest games on itch.io.</td>
    <td><b>Talk To Me:</b> an AI chat that answers questions about my experience, as me.</td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/tic-tac-toe.png" alt="A game of tic tac toe in progress against the site"></td>
    <td><img src="docs/screenshots/contact.png" alt="The contact form, with LinkedIn, GitHub and itch.io links beside it"></td>
  </tr>
  <tr>
    <td><b>Tic Tac Toe:</b> play against a minimax AI that runs on the server.</td>
    <td><b>Contact:</b> a form protected by a Cloudflare Turnstile captcha.</td>
  </tr>
</table>

### Home

* An interactive terminal in the hero.
  Commands such as `whoami`, `skills`, `certs` and `resume` print answers or scroll to the right section.
* The résumé is drawn on a `<canvas>` with a vendored copy of [pdf.js](https://mozilla.github.io/pdf.js/), and redrawn to fit when the window is resized.
* Tech badges open a short explanation, and certifications open a detail view with the issuer, date and a link to verify them.

### Projects

* **Pinned Repositories** come live from the GitHub GraphQL API.
* **Apps & Tools** is a curated list of shipped projects, each tagged with its kind, such as Discord bot or browser extension.
* **Latest Games** combines web games hosted elsewhere with the newest games from the itch.io API.

Both APIs are cached in memory for an hour.
If either one fails, its section shows a link to the profile instead of breaking the page.

### Talk To Me

The chat sends the conversation to [OpenRouter](https://openrouter.ai) with a system prompt built from my résume, so it answers in the first person.
The server keeps no state between messages: the browser sends the whole conversation each time.
The oldest messages are dropped first when a conversation outgrows the model's context window.

### Tic Tac Toe

Every move is posted to `/TicTacToe/Move`, where a minimax search picks the reply.
It plays a deliberate mistake 1% of the time, so a win is possible, just rare.

### Contact

Each message must pass a [Cloudflare Turnstile](https://www.cloudflare.com/products/turnstile/) check on the server before it is sent by email through SMTP2GO.
If the captcha can't be verified, the message is not sent.

### On every page

The footer shows a live status line: whether the site is up, the response time, and the commit that is deployed.
It polls `/api/status` every 15 seconds while the tab is visible.

## Tech stack

| Layer | Technology |
| --- | --- |
| Back end | C#, ASP.NET Core MVC on .NET 8 |
| Front end | Razor views, hand-written CSS and vanilla JavaScript, no bundler |
| Hosting | Azure App Service, behind Cloudflare |
| Secrets | Azure Key Vault, read with `DefaultAzureCredential` |
| Integrations | GitHub GraphQL API, itch.io API, OpenRouter, Cloudflare Turnstile, SMTP2GO |
| Tests | xUnit and Moq |
| CI/CD | GitHub Actions, deploying with OpenID Connect (no stored Azure password) |

## Security and performance

* **No secrets in the repository.** API keys and SMTP credentials live in Azure Key Vault and are read at runtime.
* **Content Security Policy** with a fresh nonce on every request, so only the site's own scripts can run.
  It also sets `X-Frame-Options`, `X-Content-Type-Options`, `Referrer-Policy` and `Permissions-Policy`, plus HSTS in production.
* **Behind Cloudflare.** Forwarded headers are trusted, so HTTPS redirection and client IPs work through the proxy.
* **Caching.** Static files with a `?v=` fingerprint are cached for a year as immutable.
  Unversioned files, such as the résumé PDF, revalidate on every request, so an update shows up right away.
* **Compression.** Brotli and gzip at their smallest size settings.

## Project layout

```
Controllers/            One controller per page
CustomServices/         GitHub, itch.io, OpenRouter, Turnstile and email clients
Models/                 View models and request types
Views/                  Razor views, one folder per controller
wwwroot/                CSS, JavaScript, images, the résumé PDF and vendored pdf.js
NathanPortfolio.Tests/  xUnit tests
Program.cs              Services, security headers, caching and the /api/status endpoint
```

## Running locally

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```sh
dotnet run                          # http://localhost:5057
dotnet run --launch-profile https   # also https://localhost:7227
dotnet watch run                    # reloads on changes
dotnet test NathanPortfolio.Tests   # run the tests
```

The pages load without any setup, and the contact captcha uses Cloudflare's always-pass test keys in Development.
The GitHub and itch.io feeds, the AI chat and sending email read their keys from Key Vault.
To use them locally, sign in with `az login` as an identity that can read the vault.
Without that, those sections show their fallback messages.

## Deployment

Every push to `master` runs [`azure-deploy.yml`](.github/workflows/azure-deploy.yml).
It publishes a Release build stamped with the commit hash, signs in to Azure with OpenID Connect, and deploys to App Service.
The footer's status line then shows that commit.

There is no separate test workflow, so run the tests before merging.

## Contact

The best way to reach me is the [contact form](https://www.nathan-carpenter.org/Contact) or [LinkedIn](https://www.linkedin.com/in/nathan-b-carpenter).
