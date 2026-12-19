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

    /// <summary>Kanonische Adresse der Seite (ohne abschließenden Slash), z.B. für Canonical-Links.</summary>
    public const string SiteUrl = "https://mw-software-solutions.de";

    /// <summary>Pfad relativ zu wwwroot (z.B. "img/portrait.jpg"); leer lassen, dann zeigt „Über mich" kein Bild.</summary>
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
        HeroBadge: "IT-Consultant bei Cluster Reply",
        Tagline: "Ich entwerfe und entwickle Anwendungen mit .NET und Azure, mit Schwerpunkt auf Architektur und der Modernisierung bestehender Systeme.",
        HeroWords: [".NET Lösungen", "Cloud-Anwendungen", "Microservices", "AI Agents"],
        AboutText:
            "Ich arbeite als IT-Consultant bei Cluster Reply in München, mit Schwerpunkt auf .NET und Azure. " +
            "Vorher habe ich Wirtschaftsinformatik dual studiert (B.Sc.) und bei Swiss Life Deutschland zwei Anwendungen " +
            "mitbetreut, die täglich von über 13.000 Beratern genutzt werden. " +
            "Im aktuellen Kundenprojekt pflege und erweitere ich eine .NET-4.8-Anwendung und arbeite an ihrer Ablösung " +
            "durch eine neue .NET-9-MAUI-Anwendung mit. Dabei treffe ich Architekturentscheidungen und unterstütze den " +
            "Kunden bei der Priorisierung der Epics.",
        AiText:
            "Im Alltag entwickle ich mit Claude Code und GitHub Copilot. Außerdem baue ich AI Agents und eigene " +
            "MCP-Server und beschäftige mich laufend mit neuen Werkzeugen in diesem Bereich.",
        AiFlowSteps: ["Idee", "Prompt", "Agent", "MCP-Server", "Code"],
        HobbyText: "In meiner Freizeit bin ich gern in den Bergen, im Sommer zum Wandern und im Winter zum Skifahren.",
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
                "Ich teile gewachsene Systeme in klare Service-Grenzen auf, lege Datenflüsse und Schnittstellen fest " +
                "und begleite Migrationen, aktuell von .NET 4.8 zu .NET 9 MAUI.",
                ["Systemarchitektur", ".NET MAUI", "DDD", "Migration"],
                "architecture"),
            new("Cloud-native .NET & Azure",
                "Microservices mit .NET und .NET Aspire, als Docker-Container verpackt, über GitHub Actions gebaut " +
                "und auf Azure Container Apps betrieben.",
                [".NET 10", ".NET Aspire", "Docker", "Azure Container Apps"],
                "cloud"),
            new("AI Agents & MCP",
                "Ich baue AI Agents und eigene MCP-Server auf Basis von Azure OpenAI und entwickle täglich mit " +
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
                "OrderSphere ist eine Referenzarchitektur für ein E-Commerce-System: acht Microservices auf .NET 10, " +
                "aufgebaut nach Clean Architecture und Domain-Driven Design, mit CQRS über MediatR und einem " +
                "durchgängigen Result<T>-Pattern statt Exceptions. Jeder Service hat eine eigene PostgreSQL-Datenbank, " +
                "die Kommunikation läuft asynchron über Azure Service Bus mit Outbox/Inbox-Pattern. Dazu kommen Redis " +
                "HybridCache, ein YARP-Gateway mit BFF, Auth0, OpenTelemetry, .NET Aspire für die lokale Entwicklung " +
                "sowie ein Beratungsagent mit Azure OpenAI und eigenem MCP-Server.",
                [
                    "8 Microservices · Clean Architecture · DDD · CQRS",
                    "Outbox/Inbox über Azure Service Bus, PostgreSQL pro Service",
                    "KI-Agent mit Azure OpenAI und eigenem MCP-Server",
                    "CI mit 70 % Coverage-Gate, CodeQL, Gitleaks und Trivy",
                    "azd/Bicep-Deployment auf Azure Container Apps",
                ],
                [".NET 10", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                "https://github.com/MoritzWaldau/OrderSphere",
                "orderSphere",
                "ordersphere",
                "OrderSphere ist ein eigenes Open-Source-Projekt. Es zeigt, wie ich ein verteiltes E-Commerce-System " +
                "mit .NET nach Clean Architecture und Domain-Driven Design aufbaue, von den Service-Grenzen bis zum " +
                "Deployment auf Azure.",
                [
                    new("Result<T> statt Exceptions",
                        "Fehler sind Teil des Vertrags: Handler liefern durchgängig ein Result<T> zurück, Exceptions bleiben echten Ausnahmefällen vorbehalten.",
                        "result"),
                    new("Eine Datenbank pro Service",
                        "Jeder der acht Services hat eine eigene PostgreSQL-Datenbank. Es gibt keine geteilten Tabellen, die Grenzen zwischen den Services bleiben klar.",
                        "database"),
                    new("Outbox/Inbox über Azure Service Bus",
                        "Die Services kommunizieren asynchron. Das Outbox/Inbox-Pattern stellt sicher, dass Nachrichten weder verloren gehen noch doppelt verarbeitet werden.",
                        "zap"),
                    new("YARP-Gateway mit BFF",
                        "Ein YARP-Gateway mit Backend-for-Frontend bündelt den Zugriff des Blazor-WASM-Frontends. Die Anmeldung läuft über Auth0.",
                        "gateway"),
                    new("Qualitätsprüfung in der CI",
                        "Die CI prüft ein Coverage-Gate von 70 % und scannt mit CodeQL, Gitleaks und Trivy Code, Secrets und Container.",
                        "shield"),
                    new("KI-Beratungsagent",
                        "Ein Beratungsagent auf Basis von Azure OpenAI, angebunden über einen eigenen MCP-Server.",
                        "bot"),
                ]),
            new("EmployeeManagementSystem",
                "Open Source · Cloud-Native",
                "Entstanden als Code-Challenge bei Cluster Reply und danach zu einer vollständigen Anwendung für die " +
                "Mitarbeiterverwaltung ausgebaut: .NET 9 mit .NET Aspire zur Orchestrierung, als Docker-Container " +
                "verpackt, über GitHub Actions automatisch gebaut und auf Azure Container Apps deployt.",
                [
                    ".NET Aspire Orchestrierung",
                    "CI/CD mit GitHub Actions",
                    "Docker → Azure Container Apps",
                ],
                [".NET 9", ".NET Aspire", "Docker", "GitHub Actions", "Azure Container Apps"],
                "https://github.com/MoritzWaldau/EmployeeManagementSystem",
                "employeeManagement",
                "employeemanagementsystem",
                "Das Projekt begann als Code-Challenge bei Cluster Reply. Anschließend habe ich es erweitert, um den " +
                "gesamten Weg vom Code bis zum produktiven Deployment in der Cloud abzubilden.",
                [
                    new(".NET Aspire als Orchestrierung",
                        "Services, Abhängigkeiten und Konfiguration werden zentral mit .NET Aspire orchestriert.",
                        "layers"),
                    new("Containerisierung",
                        "Die Anwendung läuft in Docker-Containern. Das ist die Grundlage für das Deployment in Azure.",
                        "box"),
                    new("Automatisierte Auslieferung",
                        "GitHub Actions baut die Anwendung und liefert sie automatisiert auf Azure Container Apps aus.",
                        "git-branch"),
                ]),
        ],
        Projects:
        [
            new("Legacy-Modernisierung im Automotive-Umfeld",
                "Mitverantwortung für die Systemarchitektur bei der Ablösung einer .NET-4.8-Anwendung durch eine neue " +
                ".NET-9-MAUI-Lösung, einschließlich Service-Grenzen, Datenflüssen und Integrationspunkten. Als einer der " +
                "technischen Ansprechpartner des OEM-Kunden stimme ich den Umfang der Epics und die Akzeptanzkriterien ab.",
                ["C#", ".NET 9", ".NET MAUI", "Systemarchitektur"],
                Link: null,
                Graphic: "legacy"),
            new("Beraterportale für 13.000+ Nutzer",
                "Betreuung und Weiterentwicklung zweier großer Anwendungen der Swiss Life Deutschland: neue " +
                "Backend-Lösungen in Java, Optimierung der Microservice-Architektur und Frontends mit JSF und VueJs. " +
                "Dazu kam das Mentoring eines dualen Studenten.",
                ["Java", "Microservices", "JSF", "VueJs"],
                Link: null,
                Graphic: "portals"),
            new("Bachelorarbeit: Ausweisdaten-Extraktion mit OCR und ML",
                "Microservice zur Extraktion und Aufbereitung von Personalausweisdaten: Texterkennung mit AWS Textract, " +
                "ML-gestützte Strukturierung, Ablage in S3 und Bereitstellung über ein VueJs-Frontend. Im Mittelpunkt " +
                "standen Genauigkeit, Performance und Skalierbarkeit.",
                ["Java 17", "Java EE", "Payara", "AWS Textract", "AWS S3", "VueJs"],
                Link: null,
                Graphic: "ocr"),
        ],
        Career:
        [
            new("04/2025 – heute",
                "IT-Consultant",
                "Cluster Reply, München",
                "Mitverantwortung für die Systemarchitektur bei der Migration von .NET 4.8 zu .NET 9 MAUI. " +
                "Technischer Ansprechpartner für den OEM-Kunden und Anlaufstelle für Architektur- und " +
                "Implementierungsfragen.",
                CvKind.Work,
                Start: new DateOnly(2025, 4, 1)),
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life Deutschland Operations GmbH, Hannover",
                "Betreuung zweier Anwendungen mit über 13.000 Nutzern, Backend-Entwicklung in Java, " +
                "Optimierung der Microservice-Architektur, Frontends mit JSF und VueJs, Mentoring eines " +
                "dualen Studenten und eines externen Kollegen.",
                CvKind.Work,
                Start: new DateOnly(2024, 9, 1), End: new DateOnly(2025, 3, 31)),
            new("09/2021 – 08/2024",
                "Duales Studium Wirtschaftsinformatik (B.Sc. 2024)",
                "Swiss Life Deutschland / Leibniz-Fachhochschule, Hannover",
                "Praxisphasen in der Anwendungsentwicklung (Java, Microservices, VueJs); Studium mit " +
                "Schwerpunkten Software-Architektur, Datenbanken und KI-gestützte Entwicklungsprozesse. " +
                "Abschluss: Bachelor of Science.",
                CvKind.Education,
                Start: new DateOnly(2021, 9, 1), End: new DateOnly(2024, 8, 31)),
            new("08/2019 – 07/2020",
                "IT-Praktikum",
                "Swiss Life Deutschland Operations GmbH, Hannover",
                "IT-Administration von Laptops und Mobilgeräten sowie Support bei technischen Problemen.",
                CvKind.Work,
                Start: new DateOnly(2019, 8, 1), End: new DateOnly(2020, 7, 31)),
            new("2021",
                "Fachhochschulreife Wirtschaft & Informatik",
                "Dr. Buhmann Schule & Akademie, Hannover",
                "Schwerpunkte Informatik, Wirtschaft und Projektmanagement.",
                CvKind.Education),
        ],
        SectionCopy: new(
            AboutKicker: "Wer ich bin",
            AboutTitle: "Über mich",
            AboutAiTitle: "KI-gestützte Entwicklung",
            AboutHobbyTitle: "Abseits des Codes",
            FocusKicker: "Schwerpunkte",
            FocusTitle: "Schwerpunkte",
            FocusIntro: "Themen, die meine Kundenprojekte und eigenen Projekte prägen.",
            SkillsKicker: "Werkzeugkasten",
            SkillsTitle: "Technologien",
            ProjectsKicker: "Ausgewählte Arbeiten",
            ProjectsTitle: "Projekte",
            ProjectsIntro: "Zwei eigene Open-Source-Projekte sowie Beispiele aus Beruf und Studium.",
            ProjectsSecondaryTitle: "Beruf und Studium",
            TimelineKicker: "Stationen",
            TimelineTitle: "Werdegang",
            ContactKicker: "Kontakt",
            ContactTitle: "Kontakt",
            ContactIntro: "Bei Fragen oder für einen fachlichen Austausch erreichen Sie mich am besten per E-Mail. In der Regel antworte ich innerhalb von 24 Stunden."),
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
            FooterBuiltWith: "Gebaut mit Blazor WebAssembly",
            NotFoundTitle: "Seite nicht gefunden",
            NotFoundLead: "Die angeforderte Seite existiert nicht oder wurde verschoben.",
            NotFoundHome: "Zur Startseite",
            NotFoundProjects: "Zu den Projekten",
            HeroLeadIn: "Ich gestalte",
            HeroCtaContact: "Kontakt aufnehmen",
            HeroCtaProjects: "Projekte ansehen",
            HeroDiagramCaption: "Architektur meines Open-Source-Projekts OrderSphere.",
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
            ProjectDetailMore: "Projektdetails",
            CaseContext: "Kontext",
            CaseArchitecture: "Architektur",
            CaseDecisions: "Entscheidungen",
            CaseNext: "Nächstes Projekt",
            DiagramCaption: "Architekturübersicht",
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
        HeroBadge: "IT Consultant at Cluster Reply",
        Tagline: "I design and build applications with .NET and Azure, with a focus on architecture and modernizing existing systems.",
        HeroWords: [".NET Solutions", "Cloud Applications", "Microservices", "AI Agents"],
        AboutText:
            "I work as an IT consultant at Cluster Reply in Munich, focusing on .NET and Azure. " +
            "Before that, I completed a dual degree in Business Informatics (B.Sc.) and helped maintain two " +
            "applications at Swiss Life Germany that are used daily by more than 13,000 advisors. " +
            "In my current client project, I maintain and extend a .NET 4.8 application and help replace it with " +
            "a new .NET 9 MAUI application. I make architecture decisions and support the client in prioritizing epics.",
        AiText:
            "I develop with Claude Code and GitHub Copilot every day. I also build AI agents and custom MCP " +
            "servers and keep up with new tools in this area.",
        AiFlowSteps: ["Idea", "Prompt", "Agent", "MCP Server", "Code"],
        HobbyText: "In my free time I like to be in the mountains, hiking in summer and skiing in winter.",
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
                "I split grown systems into clear service boundaries, define data flows and interfaces, and support " +
                "migrations, currently from .NET 4.8 to .NET 9 MAUI.",
                ["System Architecture", ".NET MAUI", "DDD", "Migration"],
                "architecture"),
            new("Cloud-Native .NET & Azure",
                "Microservices with .NET and .NET Aspire, packaged as Docker containers, built with GitHub Actions " +
                "and run on Azure Container Apps.",
                [".NET 10", ".NET Aspire", "Docker", "Azure Container Apps"],
                "cloud"),
            new("AI Agents & MCP",
                "I build AI agents and custom MCP servers based on Azure OpenAI and develop with Claude Code and " +
                "GitHub Copilot every day.",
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
                "OrderSphere is a reference architecture for an e-commerce system: eight microservices on .NET 10, " +
                "built around Clean Architecture and Domain-Driven Design, with CQRS via MediatR and a consistent " +
                "Result<T> pattern instead of exceptions. Each service has its own PostgreSQL database, and services " +
                "communicate asynchronously via Azure Service Bus using the outbox/inbox pattern. It also includes Redis " +
                "HybridCache, a YARP gateway with BFF, Auth0, OpenTelemetry, .NET Aspire for local development and an " +
                "advisory agent built on Azure OpenAI with its own MCP server.",
                [
                    "8 Microservices · Clean Architecture · DDD · CQRS",
                    "Outbox/Inbox via Azure Service Bus, PostgreSQL per Service",
                    "AI Agent with Azure OpenAI and a Custom MCP Server",
                    "CI with 70% Coverage Gate, CodeQL, Gitleaks and Trivy",
                    "azd/Bicep Deployment on Azure Container Apps",
                ],
                [".NET 10", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                "https://github.com/MoritzWaldau/OrderSphere",
                "orderSphere",
                "ordersphere",
                "OrderSphere is an open-source project of my own. It shows how I build a distributed e-commerce system " +
                "with .NET using Clean Architecture and Domain-Driven Design, from service boundaries to deployment on Azure.",
                [
                    new("Result<T> Instead of Exceptions",
                        "Errors are part of the contract: handlers consistently return a Result<T>, while exceptions are reserved for truly exceptional cases.",
                        "result"),
                    new("One Database per Service",
                        "Each of the eight services has its own PostgreSQL database. There are no shared tables, so the boundaries between services stay clear.",
                        "database"),
                    new("Outbox/Inbox via Azure Service Bus",
                        "The services communicate asynchronously. The outbox/inbox pattern ensures that messages are neither lost nor processed twice.",
                        "zap"),
                    new("YARP Gateway with BFF",
                        "A YARP gateway with a backend-for-frontend bundles access for the Blazor WASM frontend. Sign-in runs through Auth0.",
                        "gateway"),
                    new("Quality Checks in CI",
                        "CI enforces a 70% coverage gate and scans code, secrets, and containers with CodeQL, Gitleaks, and Trivy.",
                        "shield"),
                    new("AI Advisory Agent",
                        "An advisory agent powered by Azure OpenAI, connected through a custom MCP server.",
                        "bot"),
                ]),
            new("EmployeeManagementSystem",
                "Open Source · Cloud-Native",
                "Started as a code challenge at Cluster Reply and later expanded into a complete application for " +
                "employee management: .NET 9 with .NET Aspire for orchestration, packaged as Docker containers, built " +
                "automatically with GitHub Actions and deployed to Azure Container Apps.",
                [
                    ".NET Aspire Orchestration",
                    "CI/CD with GitHub Actions",
                    "Docker → Azure Container Apps",
                ],
                [".NET 9", ".NET Aspire", "Docker", "GitHub Actions", "Azure Container Apps"],
                "https://github.com/MoritzWaldau/EmployeeManagementSystem",
                "employeeManagement",
                "employeemanagementsystem",
                "The project began as a code challenge at Cluster Reply. I then extended it to cover the full path from " +
                "code to a production deployment in the cloud.",
                [
                    new(".NET Aspire for Orchestration",
                        "Services, dependencies, and configuration are orchestrated centrally with .NET Aspire.",
                        "layers"),
                    new("Containerization",
                        "The application runs in Docker containers, which is the basis for deploying to Azure.",
                        "box"),
                    new("Automated Delivery",
                        "GitHub Actions builds the application and ships it automatically to Azure Container Apps.",
                        "git-branch"),
                ]),
        ],
        Projects:
        [
            new("Legacy Modernization in the Automotive Sector",
                "Co-responsible for the system architecture behind replacing a .NET 4.8 application with a new " +
                ".NET 9 MAUI solution, including service boundaries, data flows and integration points. As one of the " +
                "technical contacts for the OEM client, I align the scope of epics and their acceptance criteria.",
                ["C#", ".NET 9", ".NET MAUI", "System Architecture"],
                Link: null,
                Graphic: "legacy"),
            new("Advisor Portals for 13,000+ Users",
                "Maintained and evolved two large applications at Swiss Life Germany: new backend solutions in Java, " +
                "optimization of the microservice architecture, and frontends with JSF and VueJs. I also mentored a " +
                "work-study student.",
                ["Java", "Microservices", "JSF", "VueJs"],
                Link: null,
                Graphic: "portals"),
            new("Bachelor's Thesis: ID Data Extraction with OCR and ML",
                "Microservice for extracting and processing ID card data: text recognition with AWS Textract, " +
                "ML-assisted data structuring, storage in S3, and delivery via a VueJs frontend. The focus was on " +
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
                "Co-responsible for the system architecture in the migration from .NET 4.8 to .NET 9 MAUI. Technical " +
                "contact for the OEM client and go-to person for architecture and implementation questions.",
                CvKind.Work,
                Start: new DateOnly(2025, 4, 1)),
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life Deutschland Operations GmbH, Hanover",
                "Maintained two applications with over 13,000 users, backend development in Java, optimization of " +
                "the microservice architecture, frontends with JSF and VueJs, mentored a work-study student and an " +
                "external colleague.",
                CvKind.Work,
                Start: new DateOnly(2024, 9, 1), End: new DateOnly(2025, 3, 31)),
            new("09/2021 – 08/2024",
                "Dual Studies in Business Informatics (B.Sc. 2024)",
                "Swiss Life Deutschland / Leibniz University of Applied Sciences, Hanover",
                "Practical phases in application development (Java, microservices, VueJs); studies focused on " +
                "software architecture, databases, and AI-assisted development processes. Degree: Bachelor of Science.",
                CvKind.Education,
                Start: new DateOnly(2021, 9, 1), End: new DateOnly(2024, 8, 31)),
            new("08/2019 – 07/2020",
                "IT Internship",
                "Swiss Life Deutschland Operations GmbH, Hanover",
                "IT administration of laptops and mobile devices, support and troubleshooting for technical issues.",
                CvKind.Work,
                Start: new DateOnly(2019, 8, 1), End: new DateOnly(2020, 7, 31)),
            new("2021",
                "University Entrance Qualification, Business & IT",
                "Dr. Buhmann Schule & Akademie, Hanover",
                "Focus areas: computer science, business, and project management.",
                CvKind.Education),
        ],
        SectionCopy: new(
            AboutKicker: "Who I Am",
            AboutTitle: "About",
            AboutAiTitle: "AI-Assisted Development",
            AboutHobbyTitle: "Beyond the Code",
            FocusKicker: "Focus Areas",
            FocusTitle: "Focus Areas",
            FocusIntro: "Topics that shape my client work and my own projects.",
            SkillsKicker: "Toolbox",
            SkillsTitle: "Technologies",
            ProjectsKicker: "Selected Work",
            ProjectsTitle: "Projects",
            ProjectsIntro: "Two open-source projects of my own, plus examples from work and university.",
            ProjectsSecondaryTitle: "Work and University",
            TimelineKicker: "Milestones",
            TimelineTitle: "Career",
            ContactKicker: "Contact",
            ContactTitle: "Contact",
            ContactIntro: "The best way to reach me is by email, whether you have a question or want to discuss a technical topic. I usually reply within 24 hours."),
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
            FooterBuiltWith: "Built with Blazor WebAssembly",
            NotFoundTitle: "Page not found",
            NotFoundLead: "The requested page does not exist or has been moved.",
            NotFoundHome: "Back to Home",
            NotFoundProjects: "View Projects",
            HeroLeadIn: "I build",
            HeroCtaContact: "Get in Touch",
            HeroCtaProjects: "View Projects",
            HeroDiagramCaption: "Architecture of my open-source project OrderSphere.",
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
            ProjectDetailMore: "Project details",
            CaseContext: "Context",
            CaseArchitecture: "Architecture",
            CaseDecisions: "Key Decisions",
            CaseNext: "Next Project",
            DiagramCaption: "Architecture overview",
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

/// <summary>
/// Station im Werdegang. <paramref name="Start"/>/<paramref name="End"/> steuern den Zeitbalken:
/// ohne Start kein Balken, ohne Ende läuft er bis heute.
/// </summary>
public sealed record CvEntry(
    string Period,
    string Role,
    string Organization,
    string Description,
    CvKind Kind,
    DateOnly? Start = null,
    DateOnly? End = null);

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
    string HeroDiagramCaption,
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
