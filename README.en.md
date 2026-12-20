# Portfolio — Moritz Waldau

*[Deutsche Version](README.md)*

Personal portfolio site of Moritz Waldau (IT consultant focused on .NET and the Azure
cloud). A single-page application built with **Blazor WebAssembly** and served
as static files from Azure Static Web Apps. Only the contact form uses a small Azure
Function; there is no database.

**Live:** https://mw-software-solutions.de

## Features

- **Dark & light mode** — follows the system until you pick one; the choice persists in
  `localStorage`, and there is no flash on load (the theme is set before first paint)
- **Restrained design** — one accent colour, typography and whitespace instead of
  effects, no animations; all content is visible immediately without script effects
- **Architecture diagrams** — static SVGs that follow the theme
- **Case studies** — a dedicated page per featured project with context, architecture,
  decisions and tech stack
- **Bilingual at runtime** — German/English, switchable without a reload; the initial
  language is derived from `navigator.language`
- **Web app manifest** — name and icon for the home screen; deliberately without an offline
  cache, so new versions are visible immediately
- **SEO** — Open Graph, Twitter cards, JSON-LD (`schema.org/Person`), `sitemap.xml`
- **Contact form with spam protection** — no CAPTCHA service and no public recipient
  address (see [Contact form](#contact-form))
- **Cookieless** — no tracking active (see [Analytics](#analytics))

## Tech stack

| Area | Technology |
|---|---|
| Framework | .NET 10, Blazor WebAssembly (standalone) |
| Styling | Custom CSS design system (design tokens, `@layer`), scoped CSS (`*.razor.css`) |
| Scripts | Vanilla JS as ES modules (`wwwroot/js/`), interop via `window.portfolio` |
| Fonts | Barlow and Barlow Semi Condensed (OFL), self-hosted as WOFF2 |
| API | Azure Functions (.NET 10, isolated), MailKit |
| Hosting | Azure Static Web Apps (Bicep), deployed with GitHub Actions |

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project Portfolio
```

The site is then available at http://localhost:5162 (HTTPS profile:
https://localhost:7191).

For hot reload during development:

```bash
dotnet watch --project Portfolio
```

The `Portfolio.slnx` solution opens directly in Visual Studio 2026 or JetBrains Rider.

> **Restart the dev server after changing files in `wwwroot/`.** Assets are
> fingerprinted and given an integrity hash at startup; if a JS file changes afterwards,
> the browser blocks the module because of the stale hash.

## Project structure

```
Portfolio.slnx                  Solution
Portfolio/
├── Program.cs                  WASM host, root components
├── App.razor                   Router
├── Components/                 Home page sections (hero, about, focus, projects, …)
│   ├── Shared/                 Building blocks: Icon, TechChip, SectionHeader, ThemeToggle,
│   │                           LocalizedComponentBase, …
│   └── Graphics/               Architecture diagrams (SVG)
├── Data/SiteContent.cs         ► all site content
├── Layout/                     MainLayout, NavMenu, SiteFooter (+ scoped CSS)
├── Pages/                      Routes (see below)
└── wwwroot/
    ├── css/                    tokens · base · components · print
    ├── js/                     main (entry, interop API) · theme · nav
    └── index.html, fonts, icons, service worker
Portfolio.Api/                  Azure Function for the contact form
Portfolio.Api.Tests/            Its tests (xUnit)
.github/workflows/              Deployment
```

### Routes

| Route | Page |
|---|---|
| `/` | Home (all sections) |
| `/projekte/{slug}` | Case study of a featured project |
| `/impressum` | Legal notice (German law, § 5 DDG) |
| `/datenschutz` | Privacy policy |
| `/not-found` | Fallback |

## Editing content

Nearly all copy lives in one place:
**[`Portfolio/Data/SiteContent.cs`](Portfolio/Data/SiteContent.cs)** — components
contain no hardcoded text.

- **Language-independent facts** are constants on `SiteContent` itself (`Name`,
  `GitHubUrl`, `LinkedInUrl`, `PortraitPath`, `Impressum`).
- **Translatable content** lives in the `Content` record, once as `Content.German`
  and once as `Content.English`: job title, tagline, about text, stats, focus areas,
  skill groups, projects (including the case study copy `Context` and `Decisions`),
  career timeline, all section headings (`SectionCopy`) and UI strings (`Chrome`).
  **Always update both language variants together.**
- **Language switching** goes through `SiteContent.SetLanguage(bool english)`;
  components inherit from `LocalizedComponentBase`, which subscribes to
  `LanguageChanged` and re-renders.

### Scripts and Blazor

The scripts in `wwwroot/js/` are deliberately small: `main.js` exposes the interop API
`window.portfolio` and then starts Blazor, `theme.js` switches light/dark, and `nav.js`
opens and closes the mobile menu.

### Placeholder convention

Values that have not been filled in yet are written as `[PLATZHALTER…]`.
`SiteContent.IsProvided(value)` detects these (and empty strings), and components
hide the affected sections automatically — so a placeholder never reaches the live
site.

To add a portrait photo, drop the file into `Portfolio/wwwroot/img/` and set
`SiteContent.PortraitPath` to the path relative to `wwwroot` (e.g.
`"img/portrait.jpg"`). If the value stays empty, the site renders an initials avatar
instead.

## Contact form

The form ([`ContactForm.razor`](Portfolio/Components/ContactForm.razor)) sends the message
to `POST /api/contact`. The function in [`Portfolio.Api`](Portfolio.Api) checks it and
forwards it to the owner's mailbox over SMTP. Nothing is stored.

Spam protection, all of it checked on the server:

- **Proof of work** — the browser solves a signed challenge in the background; each one
  works once and expires after an hour
- **Minimum time** — submissions within three seconds are rejected
- **Honeypot** — an invisible field that only bots fill in
- **Rate limit** — 3 messages per sender and 20 in total per hour, counted in memory, so
  per function instance and until it restarts
- **Content** — length limits, at most two links, plain text only; recipient and sender
  are fixed, and the visitor's address is used only as `Reply-To`

### Setup

1. Create a mailbox at the mail provider (a plain forwarding address cannot send).
2. In the Azure portal, add these under Static Web App → **Environment variables**:

   | Name | Value |
   |---|---|
   | `CONTACT_SMTP_USER` | mailbox address |
   | `CONTACT_SMTP_PASSWORD` | mailbox password |
   | `CONTACT_TO` | optional: a different recipient |
   | `CONTACT_SMTP_HOST`, `CONTACT_SMTP_PORT` | optional, default `smtp.ionos.de` and `587` |

3. Set a random signing key:

   ```powershell
   $b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); az staticwebapp appsettings set --name stapp-portfolio --resource-group rg-portfolio --setting-names "CONTACT_SIGNING_KEY=$([Convert]::ToBase64String($b))" --output none
   ```

If a setting is missing, the form says it is unavailable and points to the imprint.

Tests: `dotnet test --project Portfolio.Api.Tests`. For a local run with the
[Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local),
copy `local.settings.sample.json` to `local.settings.json` (not checked in).
`dotnet run --project Portfolio` alone starts no API; the form then shows its error
message.

## Deployment

The site runs on [Azure Static Web Apps](https://learn.microsoft.com/azure/static-web-apps/)
(Free plan).

### One-time setup

1. Create the resource (infrastructure in [`infra/main.bicep`](infra/main.bicep)):

   ```powershell
   az group create --name rg-portfolio --location westeurope
   az deployment group create --resource-group rg-portfolio --parameters infra/main.bicepparam
   ```

2. Read the deployment token and store it as the GitHub secret
   `AZURE_STATIC_WEB_APPS_API_TOKEN`:

   ```powershell
   az staticwebapp secrets list --name stapp-portfolio --resource-group rg-portfolio --query properties.apiKey -o tsv | gh secret set AZURE_STATIC_WEB_APPS_API_TOKEN
   ```

   While the secret is missing, `deploy.yml` only builds and skips the deployment.

### Custom domain

The site is set up for `https://mw-software-solutions.de` (canonical links, sitemap, Open Graph
tags; constant `SiteContent.SiteUrl`). The domain is connected once in the Azure
portal rather than in Bicep, because validation depends on DNS records at the domain
registrar:

1. Check that the site works on its `*.azurestaticapps.net` address.
2. Static Web App → **Custom domains** → **+ Add** → *Custom domain on other DNS*,
   enter `mw-software-solutions.de`, choose **TXT** validation and generate the code.
3. Create the TXT record at the registrar. Copy host and value exactly as the portal
   shows them.
4. Point the apex domain at the app: an `ALIAS`/`ANAME` record to the
   `*.azurestaticapps.net` address if the registrar supports it, otherwise an `A`
   record to the `stableInboundIP` (portal → Overview → *JSON View*).
5. Add a `CNAME` for `www` to the `*.azurestaticapps.net` address and add
   `www.mw-software-solutions.de` as a second custom domain.
6. Mark `mw-software-solutions.de` as **default** so that `www` and the `azurestaticapps.net`
   address redirect to it (check first that the Free plan offers this).
7. If the zone already has `CAA` records, add `0 issue "digicert.com"`; otherwise
   Azure cannot issue the certificate.

DNS changes can take up to 48 hours. Run
[`pages-redirect.yml`](.github/workflows/pages-redirect.yml) only once
`https://mw-software-solutions.de` loads with a valid certificate (see below).

### Workflows

[`deploy.yml`](.github/workflows/deploy.yml) runs on every push to `master` and on
pull requests:

1. tests the API and builds site and API with `dotnet publish -c Release`,
2. generates `staticwebapp.config.json` in the published `wwwroot` with
   [`build/write-swa-config.py`](build/write-swa-config.py). The script adds the
   SHA-256 hashes of the inline scripts in `index.html` to the Content Security Policy,
   because the import map changes with every build,
3. uploads the result with `Azure/static-web-apps-deploy`.

Pull requests get their own preview environment; the action posts its URL as a
comment on the PR and removes it when the PR is closed.

The template [`Portfolio/staticwebapp.config.json`](Portfolio/staticwebapp.config.json)
controls the SPA fallback, caching and security headers.

[`offline.yml`](.github/workflows/offline.yml) is a manually triggered workflow that
deploys a maintenance page. Running `deploy.yml` again restores the site.

[`pages-redirect.yml`](.github/workflows/pages-redirect.yml) replaces the old GitHub
Pages site (`https://moritz1708.github.io/Portfolio/`) with a redirect to
`https://mw-software-solutions.de`, keeping the path. A bundled service worker clears the cached
old app for returning visitors. Keep GitHub Pages enabled afterwards, or the redirect
goes away.

> **Testing after a deploy:** the service worker caches aggressively. A hard reload
> (`Ctrl`+`Shift`+`R`) shows the new version.

## Analytics

The site sets no cookies and includes no analytics or tracking services.

## Contact

- [Contact form](https://mw-software-solutions.de/#kontakt)
- GitHub: [@Moritz1708](https://github.com/Moritz1708)
- LinkedIn: [moritz-waldau](https://www.linkedin.com/in/moritz-waldau-0a5778238/)
