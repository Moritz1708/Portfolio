# Portfolio — Moritz Waldau

*[Deutsche Version](README.md)*

Personal portfolio site of Moritz Waldau (IT consultant focused on .NET and the Azure
cloud). A single-page application built with **Blazor WebAssembly** and served
entirely as static files from GitHub Pages — no backend, no database.

**Live:** https://moritzwaldau.github.io/Portfolio/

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
- **PWA** — service worker, web app manifest, installable and offline-capable
- **SEO** — Open Graph, Twitter cards, JSON-LD (`schema.org/Person`), `sitemap.xml`
- **Cookieless** — no tracking active (see [Analytics](#analytics))

## Tech stack

| Area | Technology |
|---|---|
| Framework | .NET 10, Blazor WebAssembly (standalone) |
| Styling | Custom CSS design system (design tokens, `@layer`), scoped CSS (`*.razor.css`) |
| Scripts | Vanilla JS as ES modules (`wwwroot/js/`), interop via `window.portfolio` |
| Fonts | Inter, self-hosted as WOFF2 |
| Icons | Tech logos as an SVG sprite (Devicon, MIT / Simple Icons, CC0) |
| PWA | `service-worker.js` / `service-worker.published.js` |
| Hosting | GitHub Pages via GitHub Actions |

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
  `Email`, `GitHubUrl`, `LinkedInUrl`, `PortraitPath`, `Impressum`).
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

## Deployment

Every push to `master` triggers
[`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). The workflow:

1. rewrites `<base href="/" />` in `index.html` to `/Portfolio/` (the GitHub Pages
   subpath),
2. builds with `dotnet publish -c Release`,
3. copies `index.html` to `404.html` (SPA fallback for deep links),
4. adds `.nojekyll` so the `_framework/` files are not filtered by Jekyll,
5. publishes the result to GitHub Pages.

There is also [`offline.yml`](.github/workflows/offline.yml) — a manually triggered
workflow (`workflow_dispatch`) that deploys a static maintenance page. Re-running
`deploy.yml` afterwards restores the site.

> **When testing after a deploy:** the service worker caches aggressively. A hard
> reload (`Ctrl`+`Shift`+`R`) shows the new version.

## Analytics

`index.html` contains a prepared snippet for
[GoatCounter](https://www.goatcounter.com) (cookieless analytics). As long as the
placeholder is in place the script is never even loaded — as shipped, the site is
entirely free of tracking and cookies. To enable it, replace the placeholder with
your own site code.

## Contact

- Email: moritzwaldau99@gmail.com
- GitHub: [@MoritzWaldau](https://github.com/MoritzWaldau)
- LinkedIn: [moritz-waldau](https://www.linkedin.com/in/moritz-waldau-0a5778238/)
