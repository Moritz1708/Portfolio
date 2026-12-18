# Portfolio — Moritz Waldau

*[English version](README.en.md)*

Persönliche Portfolio-Website von Moritz Waldau (IT-Consultant, Schwerpunkt .NET und
Azure Cloud). Single-Page-Anwendung auf Basis von **Blazor WebAssembly**, komplett
statisch ausgeliefert über GitHub Pages — kein Backend, keine Datenbank.

**Live:** https://moritzwaldau.github.io/Portfolio/

## Features

- **Dark & Light Mode** — folgt dem System, bis man selbst wählt; Wahl bleibt in
  `localStorage` erhalten, kein Flackern beim Laden (Theme wird vor dem ersten Paint gesetzt)
- **Schlichtes Design** — eine Akzentfarbe, Typografie und Weißraum statt Effekten,
  keine Animationen; alle Inhalte sind ohne JavaScript-Effekte sofort sichtbar
- **Architekturdiagramme** — statische SVGs, die sich dem Theme anpassen
- **Case Studies** — eigene Seite je Featured-Projekt mit Kontext, Architektur,
  Entscheidungen und Tech-Stack
- **Zweisprachig zur Laufzeit** — Deutsch/Englisch, umschaltbar ohne Reload; die
  Startsprache wird aus `navigator.language` abgeleitet
- **PWA** — Service Worker, Web-App-Manifest, installierbar und offline-fähig
- **SEO** — Open Graph, Twitter Cards, JSON-LD (`schema.org/Person`), `sitemap.xml`
- **Cookielos** — kein Tracking aktiv (siehe [Analytics](#analytics))

## Tech-Stack

| Bereich | Technologie |
|---|---|
| Framework | .NET 10, Blazor WebAssembly (standalone) |
| Styling | Eigenes CSS-Designsystem (Design-Tokens, `@layer`), Scoped CSS (`*.razor.css`) |
| Scripts | Vanilla-JS als ES-Module (`wwwroot/js/`), Interop über `window.portfolio` |
| Fonts | Inter, selbst gehostet als WOFF2 |
| Icons | Tech-Logos als SVG-Sprite (Devicon, MIT / Simple Icons, CC0) |
| PWA | `service-worker.js` / `service-worker.published.js` |
| Hosting | GitHub Pages via GitHub Actions |

## Lokal starten

Voraussetzung: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project Portfolio
```

Die Seite läuft dann auf http://localhost:5162 (HTTPS-Profil: https://localhost:7191).

Für Hot Reload während der Entwicklung:

```bash
dotnet watch --project Portfolio
```

Die Solution `Portfolio.slnx` lässt sich direkt in Visual Studio 2026 oder JetBrains
Rider öffnen.

> **Nach Änderungen an Dateien in `wwwroot/` den Dev-Server neu starten.** Die Assets
> werden beim Start mit Fingerprint und Integrity-Hash versehen; ändert sich eine
> JS-Datei danach, blockiert der Browser das Modul wegen des veralteten Hashes.

## Projektstruktur

```
Portfolio.slnx                  Solution
Portfolio/
├── Program.cs                  WASM-Host, Root-Komponenten
├── App.razor                   Router
├── Components/                 Sektionen der Startseite (Hero, About, Focus, Projects, …)
│   ├── Shared/                 Bausteine: Icon, TechChip, SectionHeader, ThemeToggle,
│   │                           LocalizedComponentBase, …
│   └── Graphics/               Architekturdiagramme (SVG)
├── Data/SiteContent.cs         ► sämtliche Inhalte der Seite
├── Layout/                     MainLayout, NavMenu, SiteFooter (+ Scoped CSS)
├── Pages/                      Routen (siehe unten)
└── wwwroot/
    ├── css/                    tokens · base · components · print
    ├── js/                     main (Einstieg, Interop-API) · theme · nav
    └── index.html, Fonts, Icons, Service Worker
.github/workflows/              Deployment
```

### Routen

| Route | Seite |
|---|---|
| `/` | Startseite (alle Sektionen) |
| `/projekte/{slug}` | Case Study eines Featured-Projekts |
| `/impressum` | Impressum |
| `/datenschutz` | Datenschutzerklärung |
| `/not-found` | Fallback |

## Inhalte pflegen

Fast alle Texte liegen zentral in **[`Portfolio/Data/SiteContent.cs`](Portfolio/Data/SiteContent.cs)** —
Komponenten enthalten kein hartkodiertes Copy.

- **Sprachunabhängige Fakten** stehen als Konstanten direkt in `SiteContent`
  (`Name`, `Email`, `GitHubUrl`, `LinkedInUrl`, `PortraitPath`, `Impressum`).
- **Übersetzbare Inhalte** liegen im Record `Content` — je einmal als
  `Content.German` und `Content.English`. Dort stehen Jobtitel, Tagline,
  Über-mich-Text, Stats, Schwerpunkte, Skill-Gruppen, Projekte (inkl. Case-Study-Texten
  `Context` und `Decisions`), Werdegang, alle Sektionsüberschriften (`SectionCopy`)
  und UI-Texte (`Chrome`). **Beide Sprachvarianten immer gemeinsam anpassen.**
- **Sprachumschaltung** läuft über `SiteContent.SetLanguage(bool english)`;
  Komponenten erben von `LocalizedComponentBase`, das `LanguageChanged` abonniert
  und neu rendert.

### Skripte und Blazor

Die Skripte in `wwwroot/js/` sind bewusst klein: `main.js` stellt die Interop-API
`window.portfolio` bereit und startet danach Blazor, `theme.js` schaltet Hell/Dunkel,
`nav.js` öffnet und schließt das mobile Menü.

### Platzhalter-Konvention

Noch nicht ausgefüllte Werte werden als `[PLATZHALTER…]` hinterlegt.
`SiteContent.IsProvided(value)` erkennt diese (sowie leere Strings), und die
Komponenten blenden die betroffenen Abschnitte automatisch aus — es erscheint also
nie ein Platzhalter auf der Live-Seite.

Ein Porträtfoto ergänzt man, indem man die Datei unter `Portfolio/wwwroot/img/`
ablegt und `SiteContent.PortraitPath` auf den Pfad relativ zu `wwwroot` setzt
(z. B. `"img/portrait.jpg"`). Bleibt der Wert leer, zeigt die Seite einen
Initialen-Avatar.

## Deployment

Jeder Push auf `master` startet
[`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). Der Workflow:

1. setzt `<base href="/" />` in `index.html` auf `/Portfolio/` (Unterpfad von
   GitHub Pages),
2. baut mit `dotnet publish -c Release`,
3. kopiert `index.html` nach `404.html` (SPA-Fallback für Deep Links),
4. legt `.nojekyll` an, damit die `_framework/`-Dateien nicht von Jekyll
   gefiltert werden,
5. veröffentlicht das Ergebnis auf GitHub Pages.

Zusätzlich gibt es [`offline.yml`](.github/workflows/offline.yml) — ein manuell
auslösbarer Workflow (`workflow_dispatch`), der eine statische Wartungsseite
deployt. Danach stellt ein erneuter Lauf von `deploy.yml` die Seite wieder her.

> **Hinweis beim Testen nach einem Deploy:** Der Service Worker cached aggressiv.
> Ein Hard Reload (`Strg`+`Umschalt`+`R`) zeigt die neue Version.

## Analytics

`index.html` enthält ein vorbereitetes Snippet für
[GoatCounter](https://www.goatcounter.com) (cookielose Reichweitenmessung). Solange
dort der Platzhalter steht, wird das Script gar nicht erst geladen — die Seite ist
im Auslieferungszustand vollständig tracking- und cookiefrei. Zum Aktivieren den
Platzhalter durch den eigenen Site-Code ersetzen.

## Kontakt

- E-Mail: moritzwaldau99@gmail.com
- GitHub: [@MoritzWaldau](https://github.com/MoritzWaldau)
- LinkedIn: [moritz-waldau](https://www.linkedin.com/in/moritz-waldau-0a5778238/)
