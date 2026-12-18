namespace Portfolio.Data;

/// <summary>
/// Zentrale Inhaltsdatei der Webseite. Sprachunabhängige Fakten (Name, Kontaktdaten)
/// stehen als statische Member zur Verfügung; übersetzbarer Inhalt liegt in
/// <see cref="Content"/> und wird über <see cref="Current"/>/<see cref="SetLanguage"/>
/// umgeschaltet (Quelle: Lebenslauf, Stand Juni 2026).
/// </summary>
public static class SiteContent
{
    public const string Name = "Moritz Waldau";

    /// <summary>Pfad relativ zu wwwroot (z.B. "img/portrait.jpg"); Datei dort ablegen oder leer lassen, dann wird ein Initialen-Avatar gezeigt.</summary>
    public const string PortraitPath = "";

    public const string Email = "moritzwaldau99@gmail.com";
    public const string GitHubUrl = "https://github.com/MoritzWaldau";
    public const string LinkedInUrl = "https://www.linkedin.com/in/moritz-waldau-0a5778238/";

    /// <summary>Aktuell aktive Sprachversion. Default Deutsch.</summary>
    public static Content Current { get; private set; } = Content.German;

    /// <summary>Feuert, wenn sich <see cref="Current"/> ändert — Komponenten abonnieren dies für Re-Render.</summary>
    public static event Action? LanguageChanged;

    public static bool IsEnglish => Current == Content.English;

    public static void SetLanguage(bool english)
    {
        var next = english ? Content.English : Content.German;
        if (Current == next)
        {
            return;
        }

        Current = next;
        LanguageChanged?.Invoke();
    }

    /// <summary>True, sobald der Wert kein [PLATZHALTER] mehr ist — Komponenten blenden unausgefüllte Teile aus.</summary>
    public static bool IsProvided(string value) =>
        !string.IsNullOrWhiteSpace(value) && !value.StartsWith("[PLATZHALTER", StringComparison.Ordinal);

    /// <summary>Initialen des Namens, z.B. für den Avatar ohne Foto.</summary>
    public static string Initials => string.Concat(
        Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(p => p[0]));

    /// <summary>Bleibt bewusst Deutsch-only (Impressumspflicht nach § 5 DDG).</summary>
    public static class Impressum
    {
        public const string FullName = Name;
        public const string Street = "Schwarmstedter Str. 2";
        public const string City = "29690 Essel";
    }
}

/// <summary>Übersetzbare Inhalte einer Sprachversion der Seite.</summary>
public sealed record Content(
    string JobTitle,
    string HeroBadge,
    string Tagline,
    string[] HeroWords,
    string AboutText,
    string AiText,
    string[] AiFlowSteps,
    string HobbyText,
    IReadOnlyList<string> AboutHighlights,
    IReadOnlyList<Stat> Stats,
    IReadOnlyList<FocusArea> Focus,
    IReadOnlyList<SkillGroup> SkillGroups,
    IReadOnlyList<FeaturedProject> FeaturedProjects,
    IReadOnlyList<Project> Projects,
    IReadOnlyList<CvEntry> Career,
    SectionCopyContent SectionCopy,
    ChromeCopyContent Chrome)
{
    public static readonly Content German = new(
        JobTitle: "IT-Consultant",
        HeroBadge: "IT-Consultant @ Cluster Reply",
        Tagline: "Systemarchitektur und Full-Stack-Entwicklung mit .NET und der Azure Cloud.",
        HeroWords: [".NET Lösungen", "Cloud-Anwendungen", "Microservices", "AI Agents"],
        AboutText:
            "Ich bin IT-Consultant bei Cluster Reply in München — mit einem klaren Schwerpunkt: .NET und die Azure Cloud. " +
            "Nach meinem dualen Studium der Wirtschaftsinformatik (B.Sc.) habe ich bei Swiss Life Deutschland Anwendungen " +
            "mitbetreut, die täglich von über 13.000 Beratern genutzt werden. " +
            "Heute verantworte ich die Pflege und Weiterentwicklung einer .NET-4.8-Legacy-Applikation, treffe " +
            "Architekturentscheidungen und unterstütze den Kunden bei der Priorisierung der Epics im Migrationsprojekt " +
            "hin zu einer modernen .NET-9-MAUI-Anwendung. Kunden schätzen mich als technischen Ansprechpartner, der " +
            "komplexe Anforderungen schnell in tragfähige Lösungen übersetzt.",
        AiText:
            "KI-gestützte Entwicklung ist fester Teil meines Alltags: Ich arbeite täglich mit Claude Code und " +
            "GitHub Copilot, baue AI Agents und eigene MCP-Server und verfolge die Entwicklungen im Agentic-Umfeld " +
            "aus erster Hand.",
        AiFlowSteps: ["Idee", "Prompt", "Agent", "MCP-Server", "Code"],
        HobbyText: "Abseits des Codes findet man mich in den Bergen — im Sommer beim Wandern, im Winter auf Skiern.",
        AboutHighlights:
        [
            "Architektur & Migration",
            "Azure & AWS",
            "AI Agents & MCP",
            "13.000+ Nutzer betreut",
            "Mentoring & Wissenstransfer",
        ],
        Stats:
        [
            new(5, "+", "Jahre Agile Softwareentwicklung", "calendar"),
            new(100, "K+", "Nutzer Anwendung betreut", "users"),
            new(5, "+", "Technologien im Stack", "layers"),
            new(2, "", "Cloud-Plattformen (AWS & Azure)", "cloud"),
        ],
        Focus:
        [
            new("Architektur & Migration",
                "Ich schneide gewachsene Systeme in klare Service-Grenzen, definiere Datenflüsse und Integrationspunkte — " +
                "und begleite Migrationen wie aktuell von .NET 4.8 zu einer modernen .NET-9-MAUI-Anwendung.",
                ["Systemarchitektur", ".NET MAUI", "DDD", "Migration"],
                "architecture"),
            new("Cloud-native .NET & Azure",
                "Von der ersten Zeile bis zum Deployment: Microservices mit .NET und .NET Aspire, containerisiert mit " +
                "Docker, automatisiert über GitHub Actions und betrieben auf Azure Container Apps.",
                [".NET 10", ".NET Aspire", "Docker", "Azure Container Apps"],
                "cloud"),
            new("AI Agents & MCP",
                "Ich baue AI Agents und eigene MCP-Server mit Azure OpenAI und arbeite täglich KI-gestützt mit " +
                "Claude Code und GitHub Copilot.",
                ["Azure OpenAI", "MCP", "Claude Code", "GitHub Copilot"],
                "ai"),
        ],
        SkillGroups:
        [
            new("Backend & Sprachen", ["C#", ".NET 4.8 – 10", ".NET MAUI", "Java 17", "Java EE", "SQL", "REST APIs"], "backend"),
            new("KI & Agentic Development", ["MCP (Model Context Protocol)", "AI Agents", "Claude Code", "GitHub Copilot", "Azure OpenAI"], "ai"),
            new("Frontend & Web", ["Blazor", "VueJs", "JSF", "HTML/CSS"], "frontend"),
            new("Cloud & Methoden", ["AWS", "Azure", "Microservice-Architektur", "Scrum", "Git"], "cloud"),
            new("Sprachen", ["Deutsch (Muttersprache)", "Englisch (gute Kenntnisse)"], "languages"),
        ],
        FeaturedProjects:
        [
            new("OrderSphere",
                "Open Source · Referenzarchitektur",
                "OrderSphere ist meine Referenzarchitektur für moderne E-Commerce-Systeme: acht Microservices auf .NET 10, " +
                "konsequent nach Clean Architecture und Domain-Driven Design geschnitten, mit CQRS über MediatR und " +
                "durchgängigem Result<T>-Pattern statt Exceptions. Jeder Service bringt seine eigene PostgreSQL-Datenbank " +
                "mit; kommuniziert wird asynchron über Azure Service Bus mit Outbox/Inbox-Pattern. Dazu kommen Redis " +
                "HybridCache, ein YARP-Gateway mit BFF, Auth0-Login, OpenTelemetry und .NET Aspire für die lokale " +
                "Orchestrierung — und obendrauf ein KI-Beratungsagent mit Azure OpenAI und eigenem MCP-Server.",
                [
                    "8 Microservices · Clean Architecture · DDD · CQRS",
                    "Outbox/Inbox über Azure Service Bus, PostgreSQL pro Service",
                    "KI-Agent mit Azure OpenAI + eigenem MCP-Server",
                    "CI mit 70 % Coverage-Gate, CodeQL, Gitleaks & Trivy",
                    "azd/Bicep-Deployment auf Azure Container Apps",
                ],
                [".NET 10", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                "https://github.com/MoritzWaldau/OrderSphere",
                "orderSphere",
                "ordersphere",
                "OrderSphere ist ein Open-Source-Projekt aus eigenem Antrieb: eine Referenzarchitektur, an der ich zeige, " +
                "wie ich ein verteiltes E-Commerce-System mit .NET konsequent nach Clean Architecture und Domain-Driven " +
                "Design schneide — von der Service-Grenze bis zum Deployment auf Azure.",
                [
                    new("Result<T> statt Exceptions",
                        "Fehler sind Teil des Vertrags: Handler liefern durchgängig ein Result<T> zurück, Exceptions bleiben echten Ausnahmefällen vorbehalten.",
                        "result"),
                    new("Eine Datenbank pro Service",
                        "Jeder der acht Services bringt seine eigene PostgreSQL-Datenbank mit — keine geteilten Tabellen, klare Service-Grenzen.",
                        "database"),
                    new("Outbox/Inbox über Azure Service Bus",
                        "Services kommunizieren asynchron; das Outbox/Inbox-Pattern sorgt dafür, dass Nachrichten weder verloren gehen noch doppelt verarbeitet werden.",
                        "zap"),
                    new("YARP-Gateway mit BFF",
                        "Ein YARP-Gateway mit Backend-for-Frontend bündelt den Zugriff des Blazor-WASM-Frontends; die Anmeldung läuft über Auth0.",
                        "gateway"),
                    new("Qualität als Gate",
                        "Die CI prüft ein Coverage-Gate von 70 % und scannt mit CodeQL, Gitleaks und Trivy Code, Secrets und Container.",
                        "shield"),
                    new("KI-Beratungsagent",
                        "Ein Beratungsagent auf Basis von Azure OpenAI, angebunden über einen eigenen MCP-Server.",
                        "bot"),
                ]),
            new("EmployeeManagementSystem",
                "Open Source · Cloud-Native",
                "Entstanden als Code-Challenge bei Cluster Reply — und ausgebaut zu einer vollwertigen, cloud-nativen " +
                "Anwendung für die Mitarbeiterverwaltung. .NET 9 mit .NET Aspire als Orchestrierung, containerisiert mit " +
                "Docker, automatisiert gebaut und ausgeliefert über GitHub Actions und produktiv deployt auf Azure " +
                "Container Apps. Ein kompaktes Projekt, das zeigt, wie ich Software von der ersten Zeile bis zum " +
                "Cloud-Deployment denke.",
                [
                    ".NET Aspire Orchestrierung",
                    "CI/CD mit GitHub Actions",
                    "Docker → Azure Container Apps",
                ],
                [".NET 9", ".NET Aspire", "Docker", "GitHub Actions", "Azure Container Apps"],
                "https://github.com/MoritzWaldau/EmployeeManagementSystem",
                "employeeManagement",
                "employeemanagementsystem",
                "Was als Code-Challenge bei Cluster Reply begann, habe ich zu einer vollwertigen, cloud-nativen Anwendung " +
                "für die Mitarbeiterverwaltung ausgebaut — mit dem Ziel, den kompletten Weg von der ersten Zeile Code bis " +
                "zum produktiven Cloud-Deployment abzubilden.",
                [
                    new(".NET Aspire als Orchestrierung",
                        "Services, Abhängigkeiten und Konfiguration werden zentral mit .NET Aspire orchestriert.",
                        "layers"),
                    new("Container first",
                        "Die Anwendung ist mit Docker containerisiert — die Grundlage für das Deployment in die Cloud.",
                        "box"),
                    new("Automatisierte Auslieferung",
                        "GitHub Actions baut die Anwendung und liefert sie automatisiert auf Azure Container Apps aus.",
                        "git-branch"),
                ]),
        ],
        Projects:
        [
            new("Legacy-Modernisierung im Automotive-Umfeld",
                "Verantwortung für die Systemarchitektur bei der Ablösung einer Legacy-.NET-4.8-Anwendung durch eine " +
                "neue .NET-9-MAUI-Lösung — inklusive Service-Grenzen, Datenflussmustern und Integrationspunkten. Als " +
                "technischer Mitansprechpartner der OEM-Kundenseite stimme ich Epic-Scopes und Akzeptanzkriterien ab.",
                ["C#", ".NET 9", ".NET MAUI", "Systemarchitektur"],
                Link: null,
                Graphic: "legacy"),
            new("Beraterportale für 13.000+ Nutzer",
                "Betreuung und Weiterentwicklung zweier großer Anwendungen der Swiss Life Deutschland: neue " +
                "Backend-Lösungen in Java, Optimierung der Microservice-Architektur und Frontends mit JSF und VueJs — " +
                "inklusive Mentoring eines dualen Studenten.",
                ["Java", "Microservices", "JSF", "VueJs"],
                Link: null,
                Graphic: "portals"),
            new("Bachelorarbeit: Ausweisdaten-Extraktion mit OCR & ML",
                "Microservice zur Extraktion und Aufbereitung von Personalausweisdaten: Texterkennung mit AWS Textract, " +
                "ML-gestützte Strukturierung, Ablage in S3 und Bereitstellung über ein VueJs-Frontend — mit Fokus auf " +
                "Genauigkeit, Performance und Skalierbarkeit.",
                ["Java 17", "Java EE", "Payara", "AWS Textract", "AWS S3", "VueJs"],
                Link: null,
                Graphic: "ocr"),
        ],
        Career:
        [
            new("04/2025 – heute",
                "IT-Consultant",
                "Cluster Reply, München",
                "Mitverantwortung für Systemarchitektur (Legacy .NET 4.8 → .NET 9 MAUI)," +
                "Ansprechpartner der OEM-Kundenseite, Unterstützung als Anlaufstelle für Architektur- und " +
                "Implementierungsfragen.",
                CvKind.Work),
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life Deutschland Operations GmbH, Hannover",
                "Betreuung zweier Anwendungen mit über 13.000 Nutzern, Backend-Entwicklung in Java, " +
                "Optimierung der Microservice-Architektur, Frontends mit JSF und VueJs, Mentoring eines " +
                "dualen Studenten und eines externen Kollegen.",
                CvKind.Work),
            new("09/2021 – 08/2024",
                "Duales Studium Wirtschaftsinformatik (B.Sc. 2024)",
                "Swiss Life Deutschland / Leibniz-Fachhochschule, Hannover",
                "Praxisphasen in der Anwendungsentwicklung (Java, Microservices, VueJs); Studium mit " +
                "Schwerpunkten Software-Architektur, Datenbanken und KI-gestützte Entwicklungsprozesse. " +
                "Abschluss: Bachelor of Science.",
                CvKind.Education),
            new("08/2019 – 07/2020",
                "IT-Praktikum",
                "Swiss Life Deutschland Operations GmbH, Hannover",
                "IT-Administration von Laptops und Mobilgeräten, Support und Problemlösung bei " +
                "technischen Herausforderungen.",
                CvKind.Work),
            new("2021",
                "Fachhochschulreife Wirtschaft & Informatik",
                "Dr. Buhmann Schule & Akademie, Hannover",
                "Schwerpunkte Informatik, Wirtschaft und Projektmanagement.",
                CvKind.Education),
        ],
        SectionCopy: new(
            AboutKicker: "Wer ich bin",
            AboutTitle: "Vom dualen Studium zur Systemarchitektur",
            AboutAiTitle: "KI im Entwickleralltag",
            AboutHobbyTitle: "Abseits des Codes",
            FocusKicker: "Schwerpunkte",
            FocusTitle: "Worauf ich mich konzentriere",
            FocusIntro: "Drei Themen, die sich durch meine Projekte ziehen — vom Kundenprojekt bis zum Open-Source-Repository.",
            SkillsKicker: "Werkzeugkasten",
            SkillsTitle: "Technologien",
            ProjectsKicker: "Ausgewählte Arbeiten",
            ProjectsTitle: "Projekte",
            ProjectsIntro: "Zwei Open-Source-Projekte aus eigenem Antrieb — und drei Stationen aus dem Projektalltag.",
            ProjectsSecondaryTitle: "Aus dem Projektalltag",
            TimelineKicker: "Stationen",
            TimelineTitle: "Mein Weg bis hierher",
            ContactKicker: "Kontakt",
            ContactTitle: "Lassen Sie uns sprechen",
            ContactIntro: "Sie haben ein Projekt, eine Frage oder Lust auf einen technischen Austausch? Schreiben Sie mir eine E-Mail — ich melde mich in der Regel innerhalb von 24 Stunden zurück."),
        Chrome: new(
            NavAbout: "Über mich",
            NavFocus: "Schwerpunkte",
            NavSkills: "Skills",
            NavProjects: "Projekte",
            NavCareer: "Werdegang",
            NavContact: "Kontakt",
            NavLabel: "Hauptnavigation",
            MenuOpen: "Menü öffnen",
            SkipLink: "Zum Inhalt springen",
            BackToTopLabel: "Nach oben scrollen",
            ThemeToggleLabel: "Hell/Dunkel umschalten",
            LanguageToggleLabel: "Sprache wechseln / Switch language",
            FooterSitemapHeading: "Sitemap",
            FooterLegalHeading: "Rechtliches",
            FooterSocialHeading: "Social",
            FooterCta: "Lust auf ein Gespräch?",
            ImpressumLabel: "Impressum",
            DatenschutzLabel: "Datenschutz",
            FooterBuiltWith: "Gebaut mit Blazor WebAssembly, GSAP & ☕ — gehostet auf GitHub Pages",
            NotFoundTitle: "Diese Seite ist im Deployment verloren gegangen.",
            NotFoundLead: "Die gesuchte Seite existiert leider nicht — ein Service im Netz antwortet nicht.",
            NotFoundHome: "Zur Startseite",
            NotFoundProjects: "Zu den Projekten",
            HeroLeadIn: "Ich gestalte",
            HeroCtaContact: "Kontakt aufnehmen",
            HeroCtaProjects: "Projekte ansehen",
            ScrollHint: "Scrollen",
            StatsLabel: "Kennzahlen",
            EmailCta: "E-Mail schreiben",
            CopyEmailLabel: "E-Mail-Adresse kopieren",
            CopiedToast: "E-Mail-Adresse kopiert",
            ViewOnGitHub: "Auf GitHub ansehen",
            ViewProject: "Zum Projekt",
            CursorView: "Ansehen",
            CurrentBadge: "Aktuell",
            GitHubUpdatedToday: "heute aktualisiert",
            GitHubUpdatedYesterday: "gestern aktualisiert",
            GitHubUpdatedDaysAgo: "vor {0} Tagen aktualisiert",
            ProjectDetailBack: "Zurück zu den Projekten",
            ProjectDetailHighlights: "Highlights",
            ProjectDetailTechStack: "Tech-Stack",
            ProjectDetailMore: "Case Study",
            CaseContext: "Kontext",
            CaseArchitecture: "Architektur",
            CaseDecisions: "Entscheidungen",
            CaseNext: "Nächstes Projekt",
            DiagramCaption: "Live-Architektur — Datenpakete zeigen den Nachrichtenfluss",
            CmdkPlaceholder: "Suchen oder Befehl eingeben…",
            CmdkNoResults: "Keine Treffer",
            CmdkSectionNav: "Navigation",
            CmdkSectionProjects: "Projekte",
            CmdkSectionActions: "Aktionen",
            CmdkTheme: "Hell/Dunkel umschalten",
            CmdkOpenLabel: "Befehlspalette öffnen (Strg/Cmd+K)",
            CmdkHint: "↑↓ navigieren · ↵ öffnen · Esc schließen"));

    public static readonly Content English = new(
        JobTitle: "IT Consultant",
        HeroBadge: "IT Consultant @ Cluster Reply",
        Tagline: "System architecture and full-stack development with .NET and the Azure Cloud.",
        HeroWords: [".NET Solutions", "Cloud Applications", "Microservices", "AI Agents"],
        AboutText:
            "I'm an IT Consultant at Cluster Reply in Munich — with a clear focus: .NET and the Azure Cloud. " +
            "After completing my dual studies in Business Informatics (B.Sc.), I helped maintain applications at " +
            "Swiss Life Germany that are used daily by more than 13,000 advisors. " +
            "Today I'm responsible for maintaining and evolving a legacy .NET 4.8 application, make architecture " +
            "decisions, and support the client in prioritizing epics for the migration project toward a modern " +
            ".NET 9 MAUI application. Clients value me as a technical point of contact who translates complex " +
            "requirements into robust solutions quickly.",
        AiText:
            "AI-assisted development is a core part of my daily work: I code with Claude Code and GitHub Copilot " +
            "every day, build AI agents and custom MCP servers, and follow the agentic ecosystem first-hand.",
        AiFlowSteps: ["Idea", "Prompt", "Agent", "MCP Server", "Code"],
        HobbyText: "Away from the keyboard you'll find me in the mountains — hiking in summer, skiing in winter.",
        AboutHighlights:
        [
            "Architecture & Migration",
            "Azure & AWS",
            "AI Agents & MCP",
            "13,000+ Users Supported",
            "Mentoring & Knowledge Transfer",
        ],
        Stats:
        [
            new(5, "+", "Years of Agile Software Development", "calendar"),
            new(100, "K+", "Users of Applications Maintained", "users"),
            new(5, "+", "Technologies in the Stack", "layers"),
            new(2, "", "Cloud Platforms (AWS & Azure)", "cloud"),
        ],
        Focus:
        [
            new("Architecture & Migration",
                "I carve grown systems into clear service boundaries, define data flows and integration points — and " +
                "guide migrations such as the current move from .NET 4.8 to a modern .NET 9 MAUI application.",
                ["System Architecture", ".NET MAUI", "DDD", "Migration"],
                "architecture"),
            new("Cloud-Native .NET & Azure",
                "From the first line of code to deployment: microservices with .NET and .NET Aspire, containerized " +
                "with Docker, automated via GitHub Actions, and running on Azure Container Apps.",
                [".NET 10", ".NET Aspire", "Docker", "Azure Container Apps"],
                "cloud"),
            new("AI Agents & MCP",
                "I build AI agents and custom MCP servers with Azure OpenAI and work AI-assisted every day with " +
                "Claude Code and GitHub Copilot.",
                ["Azure OpenAI", "MCP", "Claude Code", "GitHub Copilot"],
                "ai"),
        ],
        SkillGroups:
        [
            new("Backend & Languages", ["C#", ".NET 4.8 – 10", ".NET MAUI", "Java 17", "Java EE", "SQL", "REST APIs"], "backend"),
            new("AI & Agentic Development", ["MCP (Model Context Protocol)", "AI Agents", "Claude Code", "GitHub Copilot", "Azure OpenAI"], "ai"),
            new("Frontend & Web", ["Blazor", "VueJs", "JSF", "HTML/CSS"], "frontend"),
            new("Cloud & Methods", ["AWS", "Azure", "Microservice Architecture", "Scrum", "Git"], "cloud"),
            new("Languages", ["German (Native)", "English (Proficient)"], "languages"),
        ],
        FeaturedProjects:
        [
            new("OrderSphere",
                "Open Source · Reference Architecture",
                "OrderSphere is my reference architecture for modern e-commerce systems: eight microservices on " +
                ".NET 10, consistently structured around Clean Architecture and Domain-Driven Design, with CQRS via " +
                "MediatR and a consistent Result<T> pattern instead of exceptions. Each service brings its own " +
                "PostgreSQL database; communication happens asynchronously via Azure Service Bus with an outbox/inbox " +
                "pattern. On top of that: Redis HybridCache, a YARP gateway with BFF, Auth0 login, OpenTelemetry, and " +
                ".NET Aspire for local orchestration — plus an AI advisory agent powered by Azure OpenAI and its own MCP server.",
                [
                    "8 Microservices · Clean Architecture · DDD · CQRS",
                    "Outbox/Inbox via Azure Service Bus, PostgreSQL per Service",
                    "AI Agent with Azure OpenAI + Custom MCP Server",
                    "CI with 70% Coverage Gate, CodeQL, Gitleaks & Trivy",
                    "azd/Bicep Deployment on Azure Container Apps",
                ],
                [".NET 10", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                "https://github.com/MoritzWaldau/OrderSphere",
                "orderSphere",
                "ordersphere",
                "OrderSphere is an open-source project built on my own initiative: a reference architecture that shows " +
                "how I structure a distributed e-commerce system with .NET around Clean Architecture and Domain-Driven " +
                "Design — from service boundaries all the way to deployment on Azure.",
                [
                    new("Result<T> Instead of Exceptions",
                        "Errors are part of the contract: handlers consistently return a Result<T>, while exceptions are reserved for truly exceptional cases.",
                        "result"),
                    new("One Database per Service",
                        "Each of the eight services brings its own PostgreSQL database — no shared tables, clear service boundaries.",
                        "database"),
                    new("Outbox/Inbox via Azure Service Bus",
                        "Services communicate asynchronously; the outbox/inbox pattern ensures messages are neither lost nor processed twice.",
                        "zap"),
                    new("YARP Gateway with BFF",
                        "A YARP gateway with a backend-for-frontend bundles access for the Blazor WASM frontend; sign-in runs through Auth0.",
                        "gateway"),
                    new("Quality as a Gate",
                        "CI enforces a 70% coverage gate and scans code, secrets, and containers with CodeQL, Gitleaks, and Trivy.",
                        "shield"),
                    new("AI Advisory Agent",
                        "An advisory agent powered by Azure OpenAI, connected through a custom MCP server.",
                        "bot"),
                ]),
            new("EmployeeManagementSystem",
                "Open Source · Cloud-Native",
                "Started as a code challenge at Cluster Reply — and expanded into a full cloud-native application " +
                "for employee management. .NET 9 with .NET Aspire for orchestration, containerized with Docker, " +
                "built and shipped automatically via GitHub Actions, and deployed to production on Azure Container " +
                "Apps. A compact project that shows how I think about software from the first line of code to cloud deployment.",
                [
                    ".NET Aspire Orchestration",
                    "CI/CD with GitHub Actions",
                    "Docker → Azure Container Apps",
                ],
                [".NET 9", ".NET Aspire", "Docker", "GitHub Actions", "Azure Container Apps"],
                "https://github.com/MoritzWaldau/EmployeeManagementSystem",
                "employeeManagement",
                "employeemanagementsystem",
                "What began as a code challenge at Cluster Reply grew into a full cloud-native application for employee " +
                "management — with the goal of covering the complete path from the first line of code to a production " +
                "cloud deployment.",
                [
                    new(".NET Aspire for Orchestration",
                        "Services, dependencies, and configuration are orchestrated centrally with .NET Aspire.",
                        "layers"),
                    new("Container First",
                        "The application is containerized with Docker — the foundation for deploying to the cloud.",
                        "box"),
                    new("Automated Delivery",
                        "GitHub Actions builds the application and ships it automatically to Azure Container Apps.",
                        "git-branch"),
                ]),
        ],
        Projects:
        [
            new("Legacy Modernization in the Automotive Sector",
                "Responsible for the system architecture behind replacing a legacy .NET 4.8 application with a new " +
                ".NET 9 MAUI solution — including service boundaries, data flow patterns, and integration points. As " +
                "a technical point of contact for the OEM customer side, I align epic scopes and acceptance criteria.",
                ["C#", ".NET 9", ".NET MAUI", "System Architecture"],
                Link: null,
                Graphic: "legacy"),
            new("Advisor Portals for 13,000+ Users",
                "Maintained and evolved two large applications at Swiss Life Germany: new backend solutions in Java, " +
                "optimization of the microservice architecture, and frontends with JSF and VueJs — including " +
                "mentoring a work-study student.",
                ["Java", "Microservices", "JSF", "VueJs"],
                Link: null,
                Graphic: "portals"),
            new("Bachelor's Thesis: ID Data Extraction with OCR & ML",
                "Microservice for extracting and processing ID card data: text recognition with AWS Textract, " +
                "ML-assisted data structuring, storage in S3, and delivery via a VueJs frontend — with a focus on " +
                "accuracy, performance, and scalability.",
                ["Java 17", "Java EE", "Payara", "AWS Textract", "AWS S3", "VueJs"],
                Link: null,
                Graphic: "ocr"),
        ],
        Career:
        [
            new("04/2025 – Present",
                "IT Consultant",
                "Cluster Reply, Munich",
                "Co-responsible for system architecture (legacy .NET 4.8 → .NET 9 MAUI), point of contact for the " +
                "OEM customer side, supporting as a go-to resource for architecture and implementation questions.",
                CvKind.Work),
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life Deutschland Operations GmbH, Hanover",
                "Maintained two applications with over 13,000 users, backend development in Java, optimization of " +
                "the microservice architecture, frontends with JSF and VueJs, mentored a work-study student and an " +
                "external colleague.",
                CvKind.Work),
            new("09/2021 – 08/2024",
                "Dual Studies in Business Informatics (B.Sc. 2024)",
                "Swiss Life Deutschland / Leibniz University of Applied Sciences, Hanover",
                "Practical phases in application development (Java, microservices, VueJs); studies focused on " +
                "software architecture, databases, and AI-assisted development processes. Degree: Bachelor of Science.",
                CvKind.Education),
            new("08/2019 – 07/2020",
                "IT Internship",
                "Swiss Life Deutschland Operations GmbH, Hanover",
                "IT administration of laptops and mobile devices, support and troubleshooting for technical issues.",
                CvKind.Work),
            new("2021",
                "University Entrance Qualification, Business & IT",
                "Dr. Buhmann Schule & Akademie, Hanover",
                "Focus areas: computer science, business, and project management.",
                CvKind.Education),
        ],
        SectionCopy: new(
            AboutKicker: "Who I Am",
            AboutTitle: "From Dual Studies to System Architecture",
            AboutAiTitle: "AI in My Daily Workflow",
            AboutHobbyTitle: "Beyond the Code",
            FocusKicker: "Focus Areas",
            FocusTitle: "What I Focus On",
            FocusIntro: "Three themes that run through my work — from client projects to open-source repositories.",
            SkillsKicker: "Toolbox",
            SkillsTitle: "Technologies",
            ProjectsKicker: "Selected Work",
            ProjectsTitle: "Projects",
            ProjectsIntro: "Two open-source projects built on my own initiative — and three highlights from day-to-day project work.",
            ProjectsSecondaryTitle: "From Day-to-Day Project Work",
            TimelineKicker: "Milestones",
            TimelineTitle: "My Path So Far",
            ContactKicker: "Contact",
            ContactTitle: "Let's Talk",
            ContactIntro: "Have a project, a question, or fancy a technical exchange? Send me an email — I usually get back to you within 24 hours."),
        Chrome: new(
            NavAbout: "About",
            NavFocus: "Focus",
            NavSkills: "Skills",
            NavProjects: "Projects",
            NavCareer: "Career",
            NavContact: "Contact",
            NavLabel: "Main navigation",
            MenuOpen: "Open menu",
            SkipLink: "Skip to content",
            BackToTopLabel: "Scroll to top",
            ThemeToggleLabel: "Toggle light/dark mode",
            LanguageToggleLabel: "Sprache wechseln / Switch language",
            FooterSitemapHeading: "Sitemap",
            FooterLegalHeading: "Legal",
            FooterSocialHeading: "Social",
            FooterCta: "Up for a chat?",
            ImpressumLabel: "Imprint (German)",
            DatenschutzLabel: "Privacy Policy (German)",
            FooterBuiltWith: "Built with Blazor WebAssembly, GSAP & ☕ — hosted on GitHub Pages",
            NotFoundTitle: "This page got lost somewhere in the deployment.",
            NotFoundLead: "Sorry, the page you're looking for doesn't exist — one service in the mesh isn't responding.",
            NotFoundHome: "Back to Home",
            NotFoundProjects: "View Projects",
            HeroLeadIn: "I build",
            HeroCtaContact: "Get in Touch",
            HeroCtaProjects: "View Projects",
            ScrollHint: "Scroll",
            StatsLabel: "Key figures",
            EmailCta: "Send an Email",
            CopyEmailLabel: "Copy email address",
            CopiedToast: "Email address copied",
            ViewOnGitHub: "View on GitHub",
            ViewProject: "View Project",
            CursorView: "View",
            CurrentBadge: "Current",
            GitHubUpdatedToday: "updated today",
            GitHubUpdatedYesterday: "updated yesterday",
            GitHubUpdatedDaysAgo: "updated {0} days ago",
            ProjectDetailBack: "Back to Projects",
            ProjectDetailHighlights: "Highlights",
            ProjectDetailTechStack: "Tech Stack",
            ProjectDetailMore: "Case Study",
            CaseContext: "Context",
            CaseArchitecture: "Architecture",
            CaseDecisions: "Key Decisions",
            CaseNext: "Next Project",
            DiagramCaption: "Live architecture — data packets show the message flow",
            CmdkPlaceholder: "Search or type a command…",
            CmdkNoResults: "No results",
            CmdkSectionNav: "Navigation",
            CmdkSectionProjects: "Projects",
            CmdkSectionActions: "Actions",
            CmdkTheme: "Toggle light/dark mode",
            CmdkOpenLabel: "Open command palette (Ctrl/Cmd+K)",
            CmdkHint: "↑↓ navigate · ↵ open · Esc close"));
}

public sealed record SkillGroup(string Title, string[] Skills, string Icon);

/// <summary>Projekt aus dem Berufsalltag; <paramref name="Graphic"/> wählt die Mini-Grafik der Karte.</summary>
public sealed record Project(string Title, string Description, string[] Technologies, string? Link, string Graphic);

/// <summary>Eigenes Open-Source-Projekt (GitHub) für Featured-Karte und Case-Study-Seite.</summary>
public sealed record FeaturedProject(
    string Title,
    string Kicker,
    string Description,
    string[] Highlights,
    string[] Technologies,
    string RepoUrl,
    string Graphic,
    string Slug,
    string Context,
    IReadOnlyList<Decision> Decisions);

/// <summary>Architektur-/Technikentscheidung für die Case-Study-Seite.</summary>
public sealed record Decision(string Title, string Text, string Icon);

/// <summary>Leistungsschwerpunkt für die Sektion „Schwerpunkte".</summary>
public sealed record FocusArea(string Title, string Text, string[] Tags, string Icon);

public enum CvKind
{
    Work,
    Education,
}

public sealed record CvEntry(string Period, string Role, string Organization, string Description, CvKind Kind);

/// <summary>Kennzahl für die animierten Stat-Kacheln (Zähler zählt bis <paramref name="Value"/> hoch).</summary>
public sealed record Stat(int Value, string Suffix, string Label, string Icon);

/// <summary>Kicker/Headline/Intro je Sektion — hier zentral pflegen statt in den Komponenten.</summary>
public sealed record SectionCopyContent(
    string AboutKicker,
    string AboutTitle,
    string AboutAiTitle,
    string AboutHobbyTitle,
    string FocusKicker,
    string FocusTitle,
    string FocusIntro,
    string SkillsKicker,
    string SkillsTitle,
    string ProjectsKicker,
    string ProjectsTitle,
    string ProjectsIntro,
    string ProjectsSecondaryTitle,
    string TimelineKicker,
    string TimelineTitle,
    string ContactKicker,
    string ContactTitle,
    string ContactIntro);

/// <summary>Nav-/Footer-/Rahmen-Texte, die außerhalb der Sektionen liegen.</summary>
public sealed record ChromeCopyContent(
    string NavAbout,
    string NavFocus,
    string NavSkills,
    string NavProjects,
    string NavCareer,
    string NavContact,
    string NavLabel,
    string MenuOpen,
    string SkipLink,
    string BackToTopLabel,
    string ThemeToggleLabel,
    string LanguageToggleLabel,
    string FooterSitemapHeading,
    string FooterLegalHeading,
    string FooterSocialHeading,
    string FooterCta,
    string ImpressumLabel,
    string DatenschutzLabel,
    string FooterBuiltWith,
    string NotFoundTitle,
    string NotFoundLead,
    string NotFoundHome,
    string NotFoundProjects,
    string HeroLeadIn,
    string HeroCtaContact,
    string HeroCtaProjects,
    string ScrollHint,
    string StatsLabel,
    string EmailCta,
    string CopyEmailLabel,
    string CopiedToast,
    string ViewOnGitHub,
    string ViewProject,
    string CursorView,
    string CurrentBadge,
    string GitHubUpdatedToday,
    string GitHubUpdatedYesterday,
    string GitHubUpdatedDaysAgo,
    string ProjectDetailBack,
    string ProjectDetailHighlights,
    string ProjectDetailTechStack,
    string ProjectDetailMore,
    string CaseContext,
    string CaseArchitecture,
    string CaseDecisions,
    string CaseNext,
    string DiagramCaption,
    string CmdkPlaceholder,
    string CmdkNoResults,
    string CmdkSectionNav,
    string CmdkSectionProjects,
    string CmdkSectionActions,
    string CmdkTheme,
    string CmdkOpenLabel,
    string CmdkHint);
