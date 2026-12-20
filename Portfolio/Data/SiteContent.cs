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

    public const string GitHubUrl = "https://github.com/Moritz1708";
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

        /// <summary>Pflichtangabe nach § 5 DDG; steht nur in Impressum und Datenschutzerklärung.</summary>
        public const string Email = "moritz.waldau@mw-software-solutions.de";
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
    ContactFormContent ContactForm,
    ChromeCopyContent Chrome)
{
    public static readonly Content German = new(
        JobTitle: "IT-Consultant",
        HeroBadge: "IT-Consultant bei Cluster Reply",
        Tagline: "Ich berate und entwickle im .NET- und Azure-Umfeld. Mein Schwerpunkt liegt auf Softwarearchitektur und der Modernisierung bestehender Systeme.",
        HeroWords: [".NET Lösungen", "Cloud-Anwendungen", "Microservices", "AI Agents"],
        AboutText:
            "Als IT-Consultant bei Cluster Reply in München berate ich Kunden zu Softwarearchitektur und entwickle " +
            "Anwendungen mit .NET und Azure. In meinem aktuellen Projekt im Automotive-Umfeld verantworte ich die " +
            "Systemarchitektur mit: Eine .NET-4.8-Anwendung wird gepflegt, erweitert und durch eine neue Lösung auf " +
            "Basis von .NET 10 MAUI abgelöst. Dabei treffe ich Architekturentscheidungen und unterstütze den Kunden " +
            "bei der Priorisierung der Epics. Zuvor habe ich als Full Stack Software Engineer bei Swiss Life " +
            "Deutschland zwei Anwendungen weiterentwickelt, die täglich von über 13.000 Beratern genutzt werden.",
        AiText:
            "KI-gestützte Werkzeuge wie Claude Code und GitHub Copilot sind fester Bestandteil meiner täglichen " +
            "Arbeit. Darüber hinaus entwickle ich AI Agents und MCP-Server, über die Sprachmodelle auf Daten und " +
            "Funktionen von Anwendungen zugreifen.",
        AiFlowSteps: ["Idee", "Prompt", "Agent", "MCP-Server", "Code"],
        HobbyText: "Privat bin ich in den Bergen unterwegs, im Sommer beim Wandern und im Winter beim Skifahren.",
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
                "Ich gliedere gewachsene Systeme in klar abgegrenzte Services, definiere Datenflüsse und Schnittstellen und " +
                "begleite die Migration auf aktuelle Plattformen, derzeit von .NET 4.8 auf .NET 10 MAUI.",
                ["Systemarchitektur", ".NET MAUI", "DDD", "Migration"],
                "architecture"),
            new("Cloud-native .NET & Azure",
                "Ich entwickle Microservices mit .NET und .NET Aspire, die als Docker-Container über GitHub Actions gebaut und " +
                "auf Azure Container Apps betrieben werden.",
                [".NET 10", ".NET Aspire", "Docker", "Azure Container Apps"],
                "cloud"),
            new("AI Agents & MCP",
                "Ich entwickle AI Agents und MCP-Server auf Basis von Azure OpenAI und binde sie in .NET-Anwendungen ein.",
                ["Azure OpenAI", "MCP", "Claude Code", "GitHub Copilot"],
                "ai"),
        ],
        SkillGroups:
        [
            new("Backend & Sprachen", ["C#", ".NET 4.8 – 10", ".NET MAUI", "Java 17", "Java EE", "SQL", "REST APIs"], "backend"),
            new("KI & Agentic Development", ["MCP (Model Context Protocol)", "AI Agents", "Claude Code", "GitHub Copilot", "Azure OpenAI"], "ai"),
            new("Frontend & Web", ["Blazor", "Vue.js", "JSF", "HTML/CSS"], "frontend"),
            new("Cloud & Methoden", ["AWS", "Azure", "Microservice-Architektur", "Scrum", "Git"], "cloud"),
            new("Sprachen", ["Deutsch (Muttersprache)", "Englisch (gute Kenntnisse)"], "languages"),
        ],
        FeaturedProjects:
        [
            new("OrderSphere",
                "Open Source · Referenzarchitektur",
                "OrderSphere ist eine Referenzarchitektur für E-Commerce-Systeme mit zehn Microservices auf .NET 10. Die Services " +
                "folgen Clean Architecture und Domain-Driven Design, setzen CQRS über MediatR um und verfügen jeweils über eine " +
                "eigene PostgreSQL-Datenbank. Ereignisse werden über Azure Service Bus nach dem Outbox/Inbox-Pattern verarbeitet. " +
                "Ein YARP-Gateway mit Backend-for-Frontend bündelt die Zugriffe des Frontends, ein Beratungsagent auf Basis von " +
                "Azure OpenAI ist über einen eigenen MCP-Server angebunden.",
                [
                    "Zehn Microservices nach Clean Architecture, DDD und CQRS",
                    "Outbox/Inbox über Azure Service Bus, eine Datenbank pro Service",
                    "KI-Beratungsagent mit Azure OpenAI und eigenem MCP-Server",
                    "CI mit automatisierten Tests, CodeQL, Gitleaks und Trivy",
                    "Deployment auf Azure Container Apps mit azd und Bicep",
                ],
                [".NET 10", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                "https://github.com/Moritz1708/OrderSphere",
                "orderSphere",
                "ordersphere",
                "OrderSphere ist ein eigenes Open-Source-Projekt. Es zeigt beispielhaft, wie sich ein verteiltes " +
                "E-Commerce-System mit .NET strukturieren und betreiben lässt, von der Abgrenzung der Services bis zum Deployment " +
                "auf Azure.",
                [
                    new("Result<T> statt Exceptions",
                        "Fehler sind Teil des Vertrags: Handler geben durchgängig ein Result<T> zurück. Exceptions bleiben echten Ausnahmefällen vorbehalten.",
                        "result"),
                    new("Eine Datenbank pro Service",
                        "Jeder der zehn Services verfügt über eine eigene PostgreSQL-Datenbank. Geteilte Tabellen gibt es nicht, die Grenzen zwischen den Services bleiben damit eindeutig.",
                        "database"),
                    new("Outbox/Inbox über Azure Service Bus",
                        "Bestellungen, Zahlungen, Rechnungen und Benachrichtigungen werden über asynchrone Ereignisse verarbeitet. Das Outbox/Inbox-Pattern stellt sicher, dass Nachrichten weder verloren gehen noch doppelt verarbeitet werden.",
                        "zap"),
                    new("YARP-Gateway mit BFF",
                        "Ein YARP-Gateway mit Backend-for-Frontend bündelt die Zugriffe des Blazor-WASM-Frontends. Die Authentifizierung erfolgt über Auth0.",
                        "gateway"),
                    new("Qualitätsprüfung in der CI",
                        "Jeder Pull Request durchläuft automatisierte Tests mit Bericht zur Testabdeckung. CodeQL, Gitleaks und Trivy prüfen auf Schwachstellen, Secrets und Fehlkonfigurationen.",
                        "shield"),
                    new("KI-Beratungsagent",
                        "Ein Agent auf Basis von Azure OpenAI sucht Produkte und liest Warenkorb und Bestellungen aus. Der Zugriff erfolgt über einen eigenen MCP-Server, der die Services über das API-Gateway anspricht.",
                        "bot"),
                ]),
        ],
        Projects:
        [
            new("Legacy-Modernisierung im Automotive-Umfeld",
                "Ablösung einer .NET-4.8-Anwendung durch eine neue Lösung auf Basis von .NET 10 MAUI. Ich verantworte die " +
                "Systemarchitektur mit, einschließlich Service-Grenzen, Datenflüssen und Integrationspunkten. Als einer der " +
                "technischen Ansprechpartner des OEM-Kunden stimme ich Umfang und Akzeptanzkriterien der Epics ab.",
                ["C#", ".NET 10", ".NET MAUI", "Systemarchitektur"],
                Link: null,
                Graphic: "legacy"),
            new("Beraterportale für über 13.000 Nutzer",
                "Betreuung und Weiterentwicklung zweier großer Anwendungen der Swiss Life Deutschland. Schwerpunkte waren neue " +
                "Backend-Lösungen in Java, die Optimierung der Microservice-Architektur und Frontends mit JSF und Vue.js.",
                ["Java", "Microservices", "JSF", "Vue.js"],
                Link: null,
                Graphic: "portals"),
        ],
        Career:
        [
            new("04/2025 – heute",
                "IT-Consultant",
                "Cluster Reply, München",
                "Mitverantwortung für die Systemarchitektur bei der Migration einer Kundenanwendung von .NET 4.8 auf .NET 10 " +
                "MAUI. Technischer Ansprechpartner des OEM-Kunden für Architektur- und Implementierungsfragen.",
                CvKind.Work,
                Start: new DateOnly(2025, 4, 1)),
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life Deutschland Operations GmbH, Hannover",
                "Betreuung und Weiterentwicklung zweier Anwendungen mit über 13.000 Nutzern. Backend-Entwicklung in Java, " +
                "Optimierung der Microservice-Architektur und Frontends mit JSF und Vue.js. Mentoring eines externen Kollegen.",
                CvKind.Work,
                Start: new DateOnly(2024, 9, 1), End: new DateOnly(2025, 3, 31)),
        ],
        SectionCopy: new(
            AboutKicker: "Wer ich bin",
            AboutTitle: "Über mich",
            AboutAiTitle: "KI-gestützte Entwicklung",
            AboutHobbyTitle: "Abseits des Codes",
            FocusKicker: "Schwerpunkte",
            FocusTitle: "Schwerpunkte",
            FocusIntro: "Themen aus meinen Kundenprojekten und eigenen Projekten.",
            SkillsKicker: "Werkzeugkasten",
            SkillsTitle: "Technologien",
            ProjectsKicker: "Ausgewählte Arbeiten",
            ProjectsTitle: "Projekte",
            ProjectsIntro: "Das eigene Open-Source-Projekt OrderSphere und ausgewählte berufliche Projekte.",
            ProjectsSecondaryTitle: "Berufliche Projekte",
            TimelineKicker: "Stationen",
            TimelineTitle: "Werdegang",
            ContactKicker: "Kontakt",
            ContactTitle: "Kontakt",
            ContactIntro: "Für Anfragen und den fachlichen Austausch erreichen Sie mich am besten über dieses Formular. Ich antworte in der Regel innerhalb von 24 Stunden."),
        ContactForm: new(
            NameLabel: "Name",
            EmailLabel: "E-Mail-Adresse",
            MessageLabel: "Nachricht",
            NameError: "Bitte geben Sie Ihren Namen ein.",
            EmailError: "Bitte geben Sie eine gültige E-Mail-Adresse ein.",
            MessageError: "Bitte schreiben Sie mindestens 10 Zeichen.",
            PrivacyNote: "Ihre Angaben verwende ich nur, um Ihre Anfrage zu beantworten.",
            Submit: "Nachricht senden",
            Sending: "Wird gesendet…",
            SuccessTitle: "Nachricht gesendet",
            SuccessText: "Vielen Dank. Ich melde mich in der Regel innerhalb von 24 Stunden per E-Mail bei Ihnen.",
            ErrorUnavailable: "Die Nachricht konnte gerade nicht gesendet werden. Bitte versuchen Sie es später noch einmal.",
            ErrorRejected: "Die Nachricht wurde vom Spamschutz abgelehnt. Bitte senden Sie sie noch einmal ab.",
            ErrorRateLimited: "Es wurden gerade zu viele Nachrichten gesendet. Bitte versuchen Sie es in einer Stunde noch einmal.",
            ErrorLinks: "Bitte verwenden Sie höchstens zwei Links in der Nachricht und keinen im Namen.",
            ErrorFallback: "Meine E-Mail-Adresse finden Sie im"),
        Chrome: new(
            NavAbout: "Über mich",
            NavFocus: "Schwerpunkte",
            NavSkills: "Technologien",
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
            ScrollHint: "Scrollen",
            StatsLabel: "Kennzahlen",
            ViewOnGitHub: "Auf GitHub ansehen",
            ViewProject: "Zum Projekt",
            CursorView: "Ansehen",
            CurrentBadge: "Aktuell",
            GitHubUpdatedToday: "heute aktualisiert",
            GitHubUpdatedYesterday: "gestern aktualisiert",
            GitHubUpdatedDaysAgo: "vor {0} Tagen aktualisiert",
            ProjectDetailBack: "Zurück zu den Projekten",
            ProjectDetailHighlights: "Merkmale",
            ProjectDetailTechStack: "Technologien",
            ProjectDetailMore: "Projektdetails",
            CaseContext: "Kontext",
            CaseArchitecture: "Architektur",
            CaseDecisions: "Entscheidungen",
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
        Tagline: "I provide consulting and development for .NET and Azure, with a focus on software architecture and the modernization of existing systems.",
        HeroWords: [".NET Solutions", "Cloud Applications", "Microservices", "AI Agents"],
        AboutText:
            "As an IT consultant at Cluster Reply in Munich, I advise clients on software architecture and develop " +
            "applications with .NET and Azure. In my current project in the automotive sector, I share responsibility " +
            "for the system architecture: an existing .NET 4.8 application is maintained, extended and replaced by a " +
            "new solution based on .NET 10 MAUI. I make architecture decisions and support the client in prioritizing " +
            "epics. Previously, as a full stack software engineer at Swiss Life Germany, I worked on two applications " +
            "that more than 13,000 advisors use every day.",
        AiText:
            "AI-assisted tools such as Claude Code and GitHub Copilot are an integral part of my daily work. I also " +
            "develop AI agents and MCP servers that give language models access to application data and functions.",
        AiFlowSteps: ["Idea", "Prompt", "Agent", "MCP Server", "Code"],
        HobbyText: "Outside of work, I spend my time in the mountains, hiking in summer and skiing in winter.",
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
                "I structure systems that have grown over time into clearly separated services, define data flows and interfaces, " +
                "and support the migration to current platforms, at present from .NET 4.8 to .NET 10 MAUI.",
                ["System Architecture", ".NET MAUI", "DDD", "Migration"],
                "architecture"),
            new("Cloud-Native .NET & Azure",
                "I develop microservices with .NET and .NET Aspire that are built as Docker containers with GitHub Actions and " +
                "run on Azure Container Apps.",
                [".NET 10", ".NET Aspire", "Docker", "Azure Container Apps"],
                "cloud"),
            new("AI Agents & MCP",
                "I develop AI agents and MCP servers based on Azure OpenAI and integrate them into .NET applications.",
                ["Azure OpenAI", "MCP", "Claude Code", "GitHub Copilot"],
                "ai"),
        ],
        SkillGroups:
        [
            new("Backend & Languages", ["C#", ".NET 4.8 – 10", ".NET MAUI", "Java 17", "Java EE", "SQL", "REST APIs"], "backend"),
            new("AI & Agentic Development", ["MCP (Model Context Protocol)", "AI Agents", "Claude Code", "GitHub Copilot", "Azure OpenAI"], "ai"),
            new("Frontend & Web", ["Blazor", "Vue.js", "JSF", "HTML/CSS"], "frontend"),
            new("Cloud & Methods", ["AWS", "Azure", "Microservice Architecture", "Scrum", "Git"], "cloud"),
            new("Languages", ["German (Native)", "English (Proficient)"], "languages"),
        ],
        FeaturedProjects:
        [
            new("OrderSphere",
                "Open Source · Reference Architecture",
                "OrderSphere is a reference architecture for e-commerce systems with ten microservices on .NET 10. The services " +
                "follow Clean Architecture and Domain-Driven Design, implement CQRS with MediatR, and each have their own " +
                "PostgreSQL database. Events are processed over Azure Service Bus using the outbox/inbox pattern. A YARP gateway " +
                "with a backend-for-frontend handles all requests from the frontend, and an advisory agent based on Azure OpenAI " +
                "is connected through a custom MCP server.",
                [
                    "Ten microservices based on Clean Architecture, DDD and CQRS",
                    "Outbox/inbox over Azure Service Bus, one database per service",
                    "AI advisory agent with Azure OpenAI and a custom MCP server",
                    "CI with automated tests, CodeQL, Gitleaks and Trivy",
                    "Deployment to Azure Container Apps with azd and Bicep",
                ],
                [".NET 10", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                "https://github.com/Moritz1708/OrderSphere",
                "orderSphere",
                "ordersphere",
                "OrderSphere is an open-source project of my own. It demonstrates how a distributed e-commerce system can be " +
                "structured and operated with .NET, from defining service boundaries to deployment on Azure.",
                [
                    new("Result<T> Instead of Exceptions",
                        "Errors are part of the contract: handlers consistently return a Result<T>. Exceptions are reserved for truly exceptional cases.",
                        "result"),
                    new("One Database per Service",
                        "Each of the ten services has its own PostgreSQL database. There are no shared tables, which keeps the boundaries between services clear.",
                        "database"),
                    new("Outbox/Inbox via Azure Service Bus",
                        "Orders, payments, invoices and notifications are processed through asynchronous events. The outbox/inbox pattern ensures that messages are neither lost nor processed twice.",
                        "zap"),
                    new("YARP Gateway with BFF",
                        "A YARP gateway with a backend-for-frontend handles all requests from the Blazor WASM frontend. Authentication runs through Auth0.",
                        "gateway"),
                    new("Quality Checks in CI",
                        "Every pull request runs automated tests with a coverage report. CodeQL, Gitleaks and Trivy check for vulnerabilities, secrets and misconfigurations.",
                        "shield"),
                    new("AI Advisory Agent",
                        "An agent based on Azure OpenAI searches products and reads the cart and orders. It uses a custom MCP server that calls the services through the API gateway.",
                        "bot"),
                ]),
        ],
        Projects:
        [
            new("Legacy Modernization in the Automotive Sector",
                "Replacement of a .NET 4.8 application with a new solution based on .NET 10 MAUI. I share responsibility for the " +
                "system architecture, including service boundaries, data flows and integration points. As one of the technical " +
                "contacts for the OEM client, I align the scope and acceptance criteria of the epics.",
                ["C#", ".NET 10", ".NET MAUI", "System Architecture"],
                Link: null,
                Graphic: "legacy"),
            new("Advisor Portals for More Than 13,000 Users",
                "Maintenance and further development of two large applications at Swiss Life Germany. The work focused on new " +
                "backend solutions in Java, the optimization of the microservice architecture, and frontends with JSF and Vue.js.",
                ["Java", "Microservices", "JSF", "Vue.js"],
                Link: null,
                Graphic: "portals"),
        ],
        Career:
        [
            new("04/2025 – Present",
                "IT Consultant",
                "Cluster Reply, Munich",
                "Shared responsibility for the system architecture in the migration of a client application from .NET 4.8 to .NET " +
                "10 MAUI. Technical contact for the OEM client on architecture and implementation.",
                CvKind.Work,
                Start: new DateOnly(2025, 4, 1)),
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life Deutschland Operations GmbH, Hanover",
                "Maintenance and further development of two applications with more than 13,000 users. Backend development in " +
                "Java, optimization of the microservice architecture, and frontends with JSF and Vue.js. Mentoring of an external " +
                "colleague.",
                CvKind.Work,
                Start: new DateOnly(2024, 9, 1), End: new DateOnly(2025, 3, 31)),
        ],
        SectionCopy: new(
            AboutKicker: "Who I Am",
            AboutTitle: "About",
            AboutAiTitle: "AI-Assisted Development",
            AboutHobbyTitle: "Beyond the Code",
            FocusKicker: "Focus Areas",
            FocusTitle: "Focus Areas",
            FocusIntro: "Topics from my client work and my own projects.",
            SkillsKicker: "Toolbox",
            SkillsTitle: "Technologies",
            ProjectsKicker: "Selected Work",
            ProjectsTitle: "Projects",
            ProjectsIntro: "My open-source project OrderSphere and selected professional projects.",
            ProjectsSecondaryTitle: "Professional Projects",
            TimelineKicker: "Milestones",
            TimelineTitle: "Career",
            ContactKicker: "Contact",
            ContactTitle: "Contact",
            ContactIntro: "For inquiries and technical discussions, this form is the best way to reach me. I usually reply within 24 hours."),
        ContactForm: new(
            NameLabel: "Name",
            EmailLabel: "Email address",
            MessageLabel: "Message",
            NameError: "Please enter your name.",
            EmailError: "Please enter a valid email address.",
            MessageError: "Please write at least 10 characters.",
            PrivacyNote: "I use your details only to answer your inquiry.",
            Submit: "Send message",
            Sending: "Sending…",
            SuccessTitle: "Message sent",
            SuccessText: "Thank you. I usually reply by email within 24 hours.",
            ErrorUnavailable: "Your message could not be sent right now. Please try again later.",
            ErrorRejected: "Your message was rejected by the spam filter. Please send it again.",
            ErrorRateLimited: "Too many messages have been sent just now. Please try again in an hour.",
            ErrorLinks: "Please use at most two links in the message and none in the name.",
            ErrorFallback: "You can find my email address in the"),
        Chrome: new(
            NavAbout: "About",
            NavFocus: "Focus Areas",
            NavSkills: "Technologies",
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
            ScrollHint: "Scroll",
            StatsLabel: "Key figures",
            ViewOnGitHub: "View on GitHub",
            ViewProject: "View Project",
            CursorView: "View",
            CurrentBadge: "Current",
            GitHubUpdatedToday: "updated today",
            GitHubUpdatedYesterday: "updated yesterday",
            GitHubUpdatedDaysAgo: "updated {0} days ago",
            ProjectDetailBack: "Back to Projects",
            ProjectDetailHighlights: "Key Features",
            ProjectDetailTechStack: "Technologies",
            ProjectDetailMore: "Project details",
            CaseContext: "Context",
            CaseArchitecture: "Architecture",
            CaseDecisions: "Key Decisions",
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

/// <summary>Beschriftungen und Meldungen des Kontaktformulars; auf ErrorFallback folgt der Link zum Impressum.</summary>
public sealed record ContactFormContent(
    string NameLabel,
    string EmailLabel,
    string MessageLabel,
    string NameError,
    string EmailError,
    string MessageError,
    string PrivacyNote,
    string Submit,
    string Sending,
    string SuccessTitle,
    string SuccessText,
    string ErrorUnavailable,
    string ErrorRejected,
    string ErrorRateLimited,
    string ErrorLinks,
    string ErrorFallback);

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
    string DiagramCaption,
    string CmdkPlaceholder,
    string CmdkNoResults,
    string CmdkSectionNav,
    string CmdkSectionProjects,
    string CmdkSectionActions,
    string CmdkTheme,
    string CmdkOpenLabel,
    string CmdkHint);
