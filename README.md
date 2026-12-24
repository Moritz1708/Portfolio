# Portfolio — Moritz Waldau

*[English version](README.en.md)*

Persönliche Portfolio-Website von Moritz Waldau (IT-Consultant, Schwerpunkt .NET und
Azure Cloud). Single-Page-Anwendung auf Basis von **Blazor WebAssembly**, komplett
statisch ausgeliefert über Azure Static Web Apps. Nur das Kontaktformular nutzt eine
kleine Azure Function; eine Datenbank gibt es nicht.

**Live:** https://mw-software-solutions.de

## Features

- **Dark & Light Mode** — folgt dem System, bis man selbst wählt; Wahl bleibt in
  `localStorage` erhalten, kein Flackern beim Laden (Theme wird vor dem ersten Paint gesetzt)
- **Wissen** — Präsentationen und Dokumente zum Herunterladen; eine Datei im Ordner genügt
  (siehe [Dokumente hochladen](#dokumente-hochladen))
- **Zollstock im Hero** — vier Glieder bilden ein M, klappen beim Scrollen zusammen und öffnen
  sich als W; wer im System „Bewegung reduzieren" gewählt hat, sieht ihn still stehen
- **Grafiken aus Code** — Werdegang, Bestellablauf und Architekturdiagramm sind SVGs, das Feld
  aus 13.000 Punkten ein Canvas; alle passen sich dem Theme an
- **Case Studies** — eigene Seite je Featured-Projekt mit Kontext, Architektur,
  Entscheidungen und Tech-Stack
- **Zweisprachig zur Laufzeit** — Deutsch/Englisch, umschaltbar ohne Reload; die
  Startsprache wird aus `navigator.language` abgeleitet
- **Web-App-Manifest** — Name und Icon für den Startbildschirm; bewusst ohne Offline-Cache,
  damit neue Versionen sofort sichtbar sind
- **SEO** — Open Graph, Twitter Cards, JSON-LD (`schema.org/Person`), `sitemap.xml`
- **Kontaktformular mit Spamschutz** — ohne CAPTCHA-Dienst und ohne öffentliche
  Empfängeradresse (siehe [Kontaktformular](#kontaktformular))
- **Cookielos** — kein Tracking aktiv (siehe [Analytics](#analytics))

## Tech-Stack

| Bereich | Technologie |
|---|---|
| Framework | .NET 10, Blazor WebAssembly (standalone) |
| Styling | Eigenes CSS-Designsystem (Design-Tokens, `@layer`), Scoped CSS (`*.razor.css`) |
| Scripts | Vanilla-JS als ES-Module (`wwwroot/js/`), Interop über `window.portfolio` |
| Schrift | Instrument Sans (OFL), variabel, selbst gehostet als WOFF2 |
| API | Azure Functions (.NET 10, isolated), MailKit |
| Hosting | Azure Static Web Apps (Bicep), Deployment per GitHub Actions |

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
├── Components/                 Sektionen der Startseite (Hero, About, Timeline, Projects, …)
│   ├── Shared/                 Bausteine: DocumentShelf, DocumentCover, Icon, TwoTone,
│   │                           ThemeToggle, LocalizedComponentBase, …
│   └── Graphics/               Bestellablauf und Architekturdiagramm (SVG)
├── Data/
│   ├── SiteContent.cs          ► sämtliche Texte der Seite
│   └── Library.cs              ► Angaben zu den Dokumenten (freiwillig)
├── Layout/                     MainLayout, NavMenu, SiteFooter (+ Scoped CSS)
├── Pages/                      Routen (siehe unten)
└── wwwroot/
    ├── downloads/              ► Dokumente zum Herunterladen
    ├── css/                    tokens · base · components · shell · print
    ├── js/                     main (Einstieg, Interop-API) · theme · nav · rule · dots · pow
    └── index.html, Schrift, Icons, Service Worker
Portfolio.Api/                  Azure Function für das Kontaktformular
Portfolio.Api.Tests/            Tests dazu (xUnit)
build/                          Dokumentenliste (Build), Hosting-Konfiguration (Deployment)
.github/workflows/              Deployment
```

### Routen

| Route | Seite |
|---|---|
| `/` | Startseite (alle Sektionen) |
| `/wissen` | Alle Präsentationen und Dokumente |
| `/projekte/{slug}` | Case Study eines Featured-Projekts |
| `/impressum` | Impressum |
| `/datenschutz` | Datenschutzerklärung |
| `/not-found` | Fallback |

## Dokumente hochladen

Jede Datei im Ordner [`Portfolio/wwwroot/downloads`](Portfolio/wwwroot/downloads) steht unter
`/wissen` für alle zum Herunterladen bereit. Die drei neuesten zeigt auch die Startseite.

1. Datei benennen, zum Beispiel `2027-03 Cloud-Kosten im Griff.pptx`. Daraus werden der Titel
   „Cloud-Kosten im Griff" und das Datum 03/2027. Größe und Format ermittelt der Build.
2. Datei in den Ordner legen. Ohne Entwicklungsumgebung geht das auf GitHub: Ordner öffnen,
   **Add file → Upload files**, Datei hineinziehen, als Pull Request vorschlagen.
3. Nach dem Merge auf `master` ist das Dokument in rund zwei Minuten online.

Wer mehr zeigen will, ergänzt einen Eintrag in [`Library.cs`](Portfolio/Data/Library.cs). Alle
Angaben sind freiwillig:

```csharp
new("2027-03 Cloud-Kosten im Griff.pptx")
{
    Title = new("Cloud-Kosten im Griff", "Cloud costs under control"),
    Description = new("Ein Satz auf Deutsch.", "One sentence in English."),
    Language = DocumentLanguage.German,
    Pages = 24,
},
```

Eine Präsentation, die als PDF vorliegt, braucht zusätzlich `Kind = DocumentKind.Presentation`.

- **Vor dem Hochladen prüfen:** Die Dateien sind öffentlich, und gelöschte bleiben in der
  Git-Historie. Kundennamen, Kommentare, Foliennotizen und Dokumenteigenschaften vorher
  entfernen (in Office: *Datei → Informationen → Auf Probleme überprüfen*).
- **Dateinamen:** Die Zeichen `# % ? & + " '` funktionieren in Webadressen nicht. Der Build
  bricht dann mit einem Hinweis ab, ebenso wenn `Library.cs` eine Datei nennt, die fehlt.
- **Größe:** Der Free-Tarif von Azure erlaubt 250 MB für die ganze Seite und 100 GB
  Datenverkehr im Monat. GitHub nimmt im Browser Dateien bis 25 MB an, per `git push` bis 100 MB.

## Inhalte pflegen

Fast alle Texte liegen zentral in **[`Portfolio/Data/SiteContent.cs`](Portfolio/Data/SiteContent.cs)** —
Komponenten enthalten kein hartkodiertes Copy.

- **Sprachunabhängige Fakten** stehen als Konstanten direkt in `SiteContent`
  (`Name`, `GitHubUrl`, `LinkedInUrl`, `PortraitPath`, `Impressum`).
- **Übersetzbare Inhalte** liegen im Record `Content` — je einmal als
  `Content.German` und `Content.English`. Dort stehen Leitsatz, Über-mich-Text, Werdegang,
  Kundenprojekte, eigene Projekte (inkl. Case-Study-Texten `Context` und `Decisions`),
  Schwerpunkte, Skill-Gruppen, alle Sektionsüberschriften (`Headlines`) und UI-Texte
  (`Chrome`, `Library`, `ContactForm`). **Beide Sprachvarianten immer gemeinsam anpassen.**
- **Zweifarbige Texte:** Was zwischen `*Sternchen*` steht, erscheint in Tinte, der Rest in Grau.
- **Sprachumschaltung** läuft über `SiteContent.SetLanguage(bool english)`;
  Komponenten erben von `LocalizedComponentBase`, das `LanguageChanged` abonniert
  und neu rendert.

### Skripte und Blazor

Die Skripte in `wwwroot/js/` kommen ohne Bibliotheken aus: `main.js` stellt die Interop-API
`window.portfolio` bereit und startet danach Blazor, `theme.js` schaltet Hell/Dunkel,
`nav.js` steuert Kopfzeile und Handymenü, `rule.js` zeichnet den Zollstock, `dots.js` das
Punktfeld, `pow.js` löst die Rechenaufgabe des Kontaktformulars.

> **Keine `style`-Attribute in Razor-Dateien.** Die Content-Security-Policy (`style-src 'self'`)
> blockiert sie. Maße gehören ins Stylesheet oder in SVG-Attribute. Der Dev-Server setzt die
> Regel nicht, der Fehler zeigt sich also erst in der Vorschau-Umgebung.

### Platzhalter-Konvention

Noch nicht ausgefüllte Werte werden als `[PLATZHALTER…]` hinterlegt.
`SiteContent.IsProvided(value)` erkennt diese (sowie leere Strings), und die
Komponenten blenden die betroffenen Abschnitte automatisch aus — es erscheint also
nie ein Platzhalter auf der Live-Seite.

Ein Porträtfoto ergänzt man, indem man die Datei unter `Portfolio/wwwroot/img/`
ablegt und `SiteContent.PortraitPath` auf den Pfad relativ zu `wwwroot` setzt
(z. B. `"img/portrait.jpg"`). Bleibt der Wert leer, zeigt die Seite kein Bild.

## Kontaktformular

Das Formular ([`ContactForm.razor`](Portfolio/Components/ContactForm.razor)) schickt die
Nachricht an `POST /api/contact`. Die Function in [`Portfolio.Api`](Portfolio.Api) prüft
sie und leitet sie per SMTP an das eigene Postfach weiter. Gespeichert wird nichts.

Spamschutz, vollständig auf dem Server geprüft:

- **Rechenaufgabe** — der Browser löst im Hintergrund eine signierte Aufgabe (Proof of
  Work), die nur einmal und eine Stunde lang gilt
- **Mindestzeit** — Absenden unter drei Sekunden wird abgelehnt
- **Köderfeld** — ein unsichtbares Feld, das nur Bots ausfüllen
- **Anfragelimit** — 3 Nachrichten pro Absender und 20 insgesamt je Stunde. Gezählt wird
  im Arbeitsspeicher, also je Function-Instanz und bis zu deren Neustart
- **Inhalt** — Längengrenzen, höchstens zwei Links, nur reiner Text; Empfänger und
  Absender sind fest, die Besucheradresse steht nur in `Reply-To`

### Einrichtung

1. Beim Mailanbieter ein Postfach anlegen (eine reine Weiterleitung kann nicht senden).
2. Im Azure-Portal unter Static Web App → **Environment variables** eintragen:

   | Name | Wert |
   |---|---|
   | `CONTACT_SMTP_USER` | Adresse des Postfachs |
   | `CONTACT_SMTP_PASSWORD` | Passwort des Postfachs |
   | `CONTACT_TO` | optional: abweichender Empfänger |
   | `CONTACT_SMTP_HOST`, `CONTACT_SMTP_PORT` | optional, Standard `smtp.ionos.de` und `587` |

3. Einen zufälligen Signaturschlüssel setzen:

   ```powershell
   $b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); az staticwebapp appsettings set --name stapp-portfolio --resource-group rg-portfolio --setting-names "CONTACT_SIGNING_KEY=$([Convert]::ToBase64String($b))" --output none
   ```

Fehlt eine Einstellung, meldet das Formular, dass es nicht verfügbar ist, und verweist
auf das Impressum.

Tests: `dotnet test --project Portfolio.Api.Tests`. Für einen lokalen Durchlauf mit den
[Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
`local.settings.sample.json` nach `local.settings.json` kopieren (wird nicht eingecheckt).
`dotnet run --project Portfolio` allein startet keine API; das Formular zeigt dann die
Fehlermeldung.

## Deployment

Die Seite läuft auf [Azure Static Web Apps](https://learn.microsoft.com/azure/static-web-apps/)
(Free-Tarif).

### Einmalige Einrichtung

1. Ressource anlegen (Infrastruktur in [`infra/main.bicep`](infra/main.bicep)):

   ```powershell
   az group create --name rg-portfolio --location westeurope
   az deployment group create --resource-group rg-portfolio --parameters infra/main.bicepparam
   ```

2. Deployment-Token auslesen und als GitHub-Secret `AZURE_STATIC_WEB_APPS_API_TOKEN`
   hinterlegen:

   ```powershell
   az staticwebapp secrets list --name stapp-portfolio --resource-group rg-portfolio --query properties.apiKey -o tsv | gh secret set AZURE_STATIC_WEB_APPS_API_TOKEN
   ```

   Solange das Secret fehlt, baut `deploy.yml` nur und überspringt das Deployment.

### Eigene Domain

Die Seite ist für `https://mw-software-solutions.de` eingerichtet (Canonical-Links, Sitemap,
Open-Graph-Tags; Konstante `SiteContent.SiteUrl`). Die Domain wird einmalig im
Azure-Portal verbunden, nicht per Bicep, weil die Prüfung von DNS-Einträgen beim
Domain-Anbieter abhängt:

1. Prüfen, dass die Seite unter ihrer `*.azurestaticapps.net`-Adresse läuft.
2. Static Web App → **Custom domains** → **+ Add** → *Custom domain on other DNS*,
   `mw-software-solutions.de` eintragen, Validierung per **TXT** wählen und den Code erzeugen.
3. Beim Domain-Anbieter den TXT-Eintrag anlegen. Host und Wert genau so übernehmen,
   wie das Portal sie anzeigt.
4. Die Apex-Domain auf die App zeigen lassen: ein `ALIAS`/`ANAME`-Eintrag auf die
   `*.azurestaticapps.net`-Adresse, falls der Anbieter das kann, sonst ein `A`-Eintrag
   auf die `stableInboundIP` (Portal → Übersicht → *JSON View*).
5. `www` als `CNAME` auf die `*.azurestaticapps.net`-Adresse setzen und
   `www.mw-software-solutions.de` als zweite Custom Domain hinzufügen.
6. `mw-software-solutions.de` als **Default** markieren, damit `www` und die
   `azurestaticapps.net`-Adresse dorthin weiterleiten (vorher prüfen, ob das im
   Free-Tarif angeboten wird).
7. Falls die Zone bereits `CAA`-Einträge hat, `0 issue "digicert.com"` ergänzen, sonst
   kann Azure kein Zertifikat ausstellen.

DNS-Änderungen können bis zu 48 Stunden brauchen. Erst wenn
`https://mw-software-solutions.de` mit gültigem Zertifikat erreichbar ist, den Workflow
[`pages-redirect.yml`](.github/workflows/pages-redirect.yml) starten (siehe unten).

### Workflows

[`deploy.yml`](.github/workflows/deploy.yml) läuft bei jedem Push auf `master` und
bei Pull Requests:

1. testet die API und baut Seite und API mit `dotnet publish -c Release`,
2. erzeugt mit [`build/write-swa-config.py`](build/write-swa-config.py) die
   `staticwebapp.config.json` im veröffentlichten `wwwroot`. Das Skript trägt die
   SHA-256-Hashes der Inline-Skripte aus `index.html` in die Content-Security-Policy
   ein, weil sich die Import-Map bei jedem Build ändert,
3. lädt das Ergebnis mit `Azure/static-web-apps-deploy` hoch.

Pull Requests bekommen eine eigene Vorschau-Umgebung, deren URL die Action als
Kommentar in den PR schreibt. Beim Schließen des PRs wird sie wieder entfernt.

Die Vorlage [`Portfolio/staticwebapp.config.json`](Portfolio/staticwebapp.config.json)
regelt SPA-Fallback, Caching und Sicherheits-Header.

[`offline.yml`](.github/workflows/offline.yml) ist ein manuell auslösbarer Workflow,
der eine Wartungsseite deployt. Ein erneuter Lauf von `deploy.yml` stellt die Seite
wieder her.

[`pages-redirect.yml`](.github/workflows/pages-redirect.yml) ersetzt die alte
GitHub-Pages-Seite (`https://moritz1708.github.io/Portfolio/`) durch eine
Weiterleitung auf `https://mw-software-solutions.de`, inklusive Pfad. Ein mitgelieferter
Service Worker räumt bei wiederkehrenden Besuchern die zwischengespeicherte alte App
ab. GitHub Pages danach aktiviert lassen, sonst entfällt die Weiterleitung.

> **`service-worker.js` nicht löschen.** Die Datei cached nichts mehr. Sie räumt bei früheren
> Besuchern den alten Offline-Cache weg, sonst sähen sie weiter die alte Version.

## Analytics

Die Seite setzt keine Cookies und bindet keine Analyse- oder Tracking-Dienste ein.

## Kontakt

- [Kontaktformular](https://mw-software-solutions.de/#kontakt)
- GitHub: [@Moritz1708](https://github.com/Moritz1708)
- LinkedIn: [moritz-waldau](https://www.linkedin.com/in/moritz-waldau-0a5778238/)
