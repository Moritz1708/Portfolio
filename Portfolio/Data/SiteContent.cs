namespace Portfolio.Data;

/// <summary>
/// Zentrale Inhaltsdatei der Webseite. Sprachunabhängige Fakten (Name, Kontaktdaten)
/// stehen als statische Member zur Verfügung; übersetzbarer Inhalt liegt in
/// <see cref="Content"/> und wird über <see cref="Current"/>/<see cref="SetLanguage"/>
/// umgeschaltet (Quelle: Lebenslauf, Stand Juni 2026).
/// Dokumente im Bereich „Wissen" stehen in <see cref="Library"/>.
/// </summary>
/// <remarks>
/// In den mit „*…*" gekennzeichneten Stellen steht der Text in Tinte, der Rest in Grau
/// (Komponente TwoTone). „\u00a0" ist ein Leerzeichen ohne Zeilenumbruch, damit „.NET 10" zusammenbleibt.
/// </remarks>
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
    string[] Claim,
    string Intro,
    string AboutText,
    string AiText,
    string HobbyText,
    IReadOnlyList<CvEntry> Career,
    ModernizationProject Modernization,
    PortalProject Portals,
    IReadOnlyList<FeaturedProject> FeaturedProjects,
    IReadOnlyList<FocusArea> Focus,
    IReadOnlyList<SkillGroup> SkillGroups,
    HeadlineContent Headlines,
    LibraryContent Library,
    ContactFormContent ContactForm,
    ChromeCopyContent Chrome)
{
    public static readonly Content German = new(
        Claim: ["Ich bringe KI-Agenten", "Regeln bei."],
        Intro: "IT-Consultant bei Cluster Reply in München. KI für Entwicklungsteams, Architektur mit .NET und Azure.",
        AboutText:
            "Ich bin *IT-Consultant bei Cluster Reply in München* und entwickle Anwendungen mit .NET und Azure. Derzeit " +
            "dreht sich meine Arbeit viel um KI: *Ich richte Repositories so ein, dass alle im Team mit denselben " +
            "KI-Agenten und Regeln arbeiten.* In einem Projekt im Automotive-Umfeld verantworte ich außerdem die " +
            "Systemarchitektur mit. Davor habe ich bei Swiss Life Deutschland zwei Anwendungen weiterentwickelt, die " +
            "*täglich über 13.000 Berater* nutzen.",
        AiText:
            "Was ein Team vereinbart hat, steckt oft nur in den Köpfen. Ich schreibe es als Regeln und Skills ins " +
            "Repository. Dort findet es jeder Agent, egal wer ihn startet, und niemand muss dieselben Dinge immer wieder " +
            "erklären.",
        HobbyText: "Privat bin ich in den Bergen unterwegs, im Sommer beim Wandern und im Winter beim Skifahren.",
        Career:
        [
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life",
                "Swiss Life Deutschland Operations GmbH, Hannover",
                "Betreuung und Weiterentwicklung zweier Anwendungen mit über 13.000 Nutzern. Backend-Entwicklung in Java, " +
                "Optimierung der Microservice-Architektur und Frontends mit JSF und Vue.js. Mentoring eines externen Kollegen.",
                Start: new DateOnly(2024, 9, 1), End: new DateOnly(2025, 3, 31)),
            new("04/2025 – heute",
                "IT-Consultant",
                "Cluster Reply",
                "Cluster Reply, München",
                "Mitverantwortung für die Systemarchitektur bei der Migration einer Kundenanwendung von .NET\u00a04.8 auf .NET\u00a010 " +
                "MAUI, technischer Ansprechpartner des OEM-Kunden. Aufbau eines einheitlichen KI-Setups im Repository und Agentic " +
                "Workflows für eine GitHub-Organisation.",
                Start: new DateOnly(2025, 4, 1)),
        ],
        Modernization: new(
            "*Legacy-Modernisierung im Automotive-Umfeld.* Eine Anwendung auf .NET\u00a04.8 wird gepflegt, erweitert und dabei durch " +
            "eine neue Lösung auf Basis von .NET\u00a010 MAUI abgelöst.",
            "Ich verantworte die Systemarchitektur mit, einschließlich Service-Grenzen, Datenflüssen und " +
            "Integrationspunkten. Als einer der technischen Ansprechpartner des OEM-Kunden stimme ich Umfang und " +
            "Akzeptanzkriterien der Epics ab.",
            From: "Bestehende Anwendung",
            To: "Neue Lösung"),
        Portals: new(
            "13.000",
            "13.000 Punkte, jeder steht für einen Berater.",
            "*Beraterportale bei Swiss Life Deutschland.* Über 13.000 Berater arbeiten täglich mit den beiden Anwendungen, " +
            "die ich dort betreut und weiterentwickelt habe.",
            "Schwerpunkte waren neue Backend-Lösungen in Java, die Optimierung der Microservice-Architektur und Frontends " +
            "mit JSF und Vue.js."),
        FeaturedProjects:
        [
            new("OrderSphere",
                Slug: "ordersphere",
                RepoUrl: "https://github.com/Moritz1708/OrderSphere",
                Claim: "Ein Onlineshop aus zehn Services, offen auf GitHub.",
                Description:
                    "An diesem eigenen Projekt zeige ich, wie sich ein verteiltes System mit .NET\u00a010 aufbauen und auf Azure " +
                    "betreiben lässt. Jeder Service hat eine eigene PostgreSQL-Datenbank. Was eine Bestellung auslöst, läuft " +
                    "über Azure Service Bus. Auch das KI-Setup mit Agents, Skills und Regeln liegt offen im Repository.",
                TraceTitle: "Was bei einer Bestellung passiert",
                TraceLegend: "Jede graue Linie ist ein Service. Dick gezeichnet sind Nachrichten über Azure Service Bus, dünn direkte Aufrufe.",
                TraceSteps:
                [
                    new("Kasse", "Ordering holt den Warenkorb bei Basket und lässt den Bestand bei Catalog reservieren."),
                    new("Zahlung", "Ein Worker legt die Bestellung an und fordert bei Payment die Zahlung an."),
                    new("Bestätigung", "Nach der Zahlung bucht Catalog den Bestand ab. Schlägt sie fehl, wird die Bestellung storniert und die Reservierung gelöst."),
                    new("Versand der Nachrichten", "Invoicing erzeugt die Rechnung als PDF, Notification schreibt dem Kunden, Webhooks informiert angebundene Systeme."),
                ],
                Context:
                    "*OrderSphere ist ein eigenes Open-Source-Projekt.* Es zeigt beispielhaft, wie sich ein verteiltes " +
                    "E-Commerce-System mit .NET strukturieren und betreiben lässt, *von der Abgrenzung der Services bis zum " +
                    "Deployment auf Azure.*",
                Highlights:
                [
                    "Zehn Microservices nach Clean Architecture, DDD und CQRS",
                    "Outbox/Inbox über Azure Service Bus, eine Datenbank pro Service",
                    "KI-Beratungsagent mit Azure OpenAI und eigenem MCP-Server",
                    "CI mit automatisierten Tests, CodeQL, Gitleaks und Trivy",
                    "Deployment auf Azure Container Apps mit azd und Bicep",
                ],
                Technologies: [".NET\u00a010", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                Decisions:
                [
                    new("Result<T> statt Exceptions",
                        "Fehler sind Teil des Vertrags: Handler geben durchgängig ein Result<T> zurück. Exceptions bleiben echten Ausnahmefällen vorbehalten."),
                    new("Eine Datenbank pro Service",
                        "Jeder der zehn Services verfügt über eine eigene PostgreSQL-Datenbank. Geteilte Tabellen gibt es nicht, die Grenzen zwischen den Services bleiben damit eindeutig."),
                    new("Outbox/Inbox über Azure Service Bus",
                        "Bestellungen, Zahlungen, Rechnungen und Benachrichtigungen werden über asynchrone Ereignisse verarbeitet. Das Outbox/Inbox-Pattern stellt sicher, dass Nachrichten weder verloren gehen noch doppelt verarbeitet werden."),
                    new("YARP-Gateway mit BFF",
                        "Ein YARP-Gateway mit Backend-for-Frontend bündelt die Zugriffe des Blazor-WASM-Frontends. Die Authentifizierung erfolgt über Auth0."),
                    new("Qualitätsprüfung in der CI",
                        "Jeder Pull Request durchläuft automatisierte Tests mit Bericht zur Testabdeckung. CodeQL, Gitleaks und Trivy prüfen auf Schwachstellen, Secrets und Fehlkonfigurationen."),
                    new("KI-Beratungsagent",
                        "Ein Agent auf Basis von Azure OpenAI sucht Produkte und liest Warenkorb und Bestellungen aus. Der Zugriff erfolgt über einen eigenen MCP-Server, der die Services über das API-Gateway anspricht."),
                    new("KI-Setup für die Entwicklung",
                        "Eigene Agents für Claude Code übernehmen Planung, Umsetzung, Tests und Review, Regeln gelten je nach Dateipfad. Ein Hook prüft bearbeitete C#- und Razor-Dateien und meldet Verstöße gegen zentrale Konventionen."),
                ]),
        ],
        Focus:
        [
            new("KI-Setup im Repository",
                "Jeder Agent bekommt eine klare Zuständigkeit und feste Regeln. Häufige Abläufe stehen als Skills bereit, " +
                "Teilaufgaben übernehmen Subagents. Das Setup liegt beim Code im Repository und gilt für alle im Team."),
            new("GitHub Agentic Workflows",
                "Für eine GitHub-Organisation baue ich Workflows, in denen ein KI-Agent mitarbeitet. Sein Auftrag steht in " +
                "normaler Sprache in einer Markdown-Datei und läuft über GitHub\u00a0Actions. Ändern darf der Agent nur, was vorher " +
                "freigegeben\u00a0ist."),
            new("Spec-Driven Development",
                "Vor dem Code steht bei mir die Spezifikation. Sie hält fest, was entstehen soll und wann es fertig\u00a0ist. Daraus " +
                "werden Plan und Aufgaben, erst danach schreibt der Agent Code."),
            new("KI-Agenten & MCP",
                "Ich entwickle KI-Agenten mit Azure OpenAI und binde sie in .NET-Anwendungen ein. Über eigene MCP-Server greifen " +
                "sie auf Daten und Funktionen der Anwendung zu."),
            new("Architektur & Migration",
                "Ich gliedere gewachsene Systeme in klar abgegrenzte Services, definiere Datenflüsse und Schnittstellen und " +
                "begleite die Migration auf aktuelle Plattformen, derzeit von .NET\u00a04.8 auf .NET\u00a010 MAUI."),
            new("Cloud-native .NET & Azure",
                "Ich entwickle Microservices mit .NET und .NET Aspire, die als Docker-Container über GitHub Actions gebaut und " +
                "auf Azure Container Apps betrieben werden."),
        ],
        SkillGroups:
        [
            new("KI & Agentic Development", ["Claude Code", "GitHub Copilot", "Agents, Skills & Rules", "GitHub Agentic Workflows", "Spec-Driven Development", "MCP", "Microsoft Agent Framework", "Azure OpenAI"]),
            new("Backend", ["C#", ".NET\u00a04.8\u00a0–\u00a010", ".NET MAUI", ".NET Aspire", "Java\u00a017", "Java EE", "SQL", "REST APIs"]),
            new("Frontend & Web", ["Blazor", "Vue.js", "JSF", "HTML/CSS"]),
            new("Cloud & Methoden", ["Azure", "AWS", "Docker", "GitHub Actions", "Microservices", "Scrum", "Git"]),
            new("Sprachen", ["Deutsch (Muttersprache)", "Englisch (gute Kenntnisse)"]),
        ],
        Headlines: new(
            About: "Über mich",
            Career: "Werdegang",
            Projects: "Projekte",
            Library: "*Wissen.* Präsentationen und Dokumente zum Herunterladen.",
            Focus: "*Schwerpunkte.* Woran ich arbeite.",
            Skills: "*Technische Daten.* Womit ich arbeite.",
            Contact: "*Schreiben Sie mir.* Ich antworte in der Regel innerhalb von 24 Stunden."),
        Library: new(
            PageTitle: "Wissen",
            Description: "Präsentationen und Dokumente von Moritz Waldau zu Softwarearchitektur, .NET und Azure. Frei zum Herunterladen.",
            All: "Alle",
            ShowAll: "Alle Dokumente ansehen",
            FilterLabel: "Nach Art filtern",
            Presentations: "Präsentationen",
            Documents: "Dokumente",
            Download: "Herunterladen",
            Open: "Im Browser öffnen",
            NewTab: "neuer Tab",
            Pages: "Seiten",
            Slides: "Folien",
            Empty: "Hier liegt noch nichts. Die ersten Dokumente folgen.",
            GermanLanguage: "Deutsch",
            EnglishLanguage: "Englisch"),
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
            NavProjects: "Projekte",
            NavLibrary: "Wissen",
            NavTech: "Technik",
            NavContact: "Kontakt",
            NavLabel: "Hauptnavigation",
            MenuOpen: "Menü öffnen",
            SkipLink: "Zum Inhalt springen",
            ThemeToggleLabel: "Hell/Dunkel umschalten",
            LanguageToggleLabel: "Sprache wechseln / Switch language",
            FooterLabel: "Rechtliches und Profile",
            ImpressumLabel: "Impressum",
            DatenschutzLabel: "Datenschutz",
            NotFoundTitle: "Seite nicht gefunden",
            NotFoundLead: "Die angeforderte Seite existiert nicht oder wurde verschoben.",
            NotFoundHome: "Zur Startseite",
            NotFoundProjects: "Zu den Projekten",
            HeroCtaContact: "Kontakt aufnehmen",
            HeroCtaProjects: "Projekte ansehen",
            ViewOnGitHub: "Code auf GitHub",
            ProjectDetailMore: "Architektur und Entscheidungen",
            ProjectDetailBack: "Zurück zu den Projekten",
            ProjectDetailTechStack: "Technologien",
            ProjectDetailDocuments: "Unterlagen zum Projekt",
            CaseArchitecture: "Architektur",
            CaseDecisions: "Entscheidungen"));

    public static readonly Content English = new(
        Claim: ["I teach AI agents", "the rules."],
        Intro: "IT consultant at Cluster Reply in Munich. AI for development teams, architecture with .NET and Azure.",
        AboutText:
            "I’m an *IT consultant at Cluster Reply in Munich* and build applications with .NET and Azure. Much of my work " +
            "currently revolves around AI: *I set up repositories so that everyone on the team works with the same AI agents " +
            "and rules.* I also share responsibility for the system architecture of a project in the automotive sector. " +
            "Before that, at Swiss Life Germany, I worked on two applications that *more than 13,000 advisors use every day.*",
        AiText:
            "What a team has agreed on often exists only in people’s heads. I write it down in the repository as rules and " +
            "skills. Every agent finds it there, no matter who starts it, and nobody has to explain the same things over " +
            "and over.",
        HobbyText: "Outside of work, I spend my time in the mountains, hiking in summer and skiing in winter.",
        Career:
        [
            new("09/2024 – 03/2025",
                "Full Stack Software Engineer (Java)",
                "Swiss Life",
                "Swiss Life Deutschland Operations GmbH, Hanover",
                "Maintenance and further development of two applications with more than 13,000 users. Backend development in " +
                "Java, optimization of the microservice architecture, and frontends with JSF and Vue.js. Mentoring of an external " +
                "colleague.",
                Start: new DateOnly(2024, 9, 1), End: new DateOnly(2025, 3, 31)),
            new("04/2025 – Present",
                "IT Consultant",
                "Cluster Reply",
                "Cluster Reply, Munich",
                "Shared responsibility for the system architecture in the migration of a client application from .NET\u00a04.8 to .NET\u00a0" +
                "10 MAUI, technical contact for the OEM client. Creation of a shared AI setup in the repository and of agentic " +
                "workflows for a GitHub organization.",
                Start: new DateOnly(2025, 4, 1)),
        ],
        Modernization: new(
            "*Legacy modernization in the automotive sector.* A .NET\u00a04.8 application is maintained, extended and, along the " +
            "way, replaced by a new solution based on .NET\u00a010 MAUI.",
            "I share responsibility for the system architecture, including service boundaries, data flows and integration " +
            "points. As one of the technical contacts for the OEM client, I align the scope and acceptance criteria of the " +
            "epics.",
            From: "Existing application",
            To: "New solution"),
        Portals: new(
            "13,000",
            "13,000 dots, one for every advisor.",
            "*Advisor portals at Swiss Life Germany.* More than 13,000 advisors work every day with the two applications I " +
            "maintained and developed further there.",
            "The work focused on new backend solutions in Java, the optimization of the microservice architecture, and " +
            "frontends with JSF and Vue.js."),
        FeaturedProjects:
        [
            new("OrderSphere",
                Slug: "ordersphere",
                RepoUrl: "https://github.com/Moritz1708/OrderSphere",
                Claim: "An online shop made of ten services, open on GitHub.",
                Description:
                    "This project of my own shows how a distributed system can be built with .NET\u00a010 and run on Azure. Every " +
                    "service has its own PostgreSQL database. Everything an order sets in motion travels over Azure Service Bus. The AI " +
                    "setup with its agents, skills and rules is public in the repository as well.",
                TraceTitle: "What happens when an order comes in",
                TraceLegend: "Every grey line is a service. Thick lines are messages over Azure Service Bus, thin lines are direct calls.",
                TraceSteps:
                [
                    new("Checkout", "Ordering fetches the cart from Basket and has Catalog reserve the stock."),
                    new("Payment", "A worker creates the order and requests the payment from Payment."),
                    new("Confirmation", "Once the payment is in, Catalog deducts the stock. If it fails, the order is cancelled and the reservation released."),
                    new("Messages", "Invoicing creates the invoice as a PDF, Notification writes to the customer, Webhooks informs connected systems."),
                ],
                Context:
                    "*OrderSphere is an open-source project of my own.* It demonstrates how a distributed e-commerce system can be " +
                    "structured and operated with .NET, *from defining service boundaries to deployment on Azure.*",
                Highlights:
                [
                    "Ten microservices based on Clean Architecture, DDD and CQRS",
                    "Outbox/inbox over Azure Service Bus, one database per service",
                    "AI advisory agent with Azure OpenAI and a custom MCP server",
                    "CI with automated tests, CodeQL, Gitleaks and Trivy",
                    "Deployment to Azure Container Apps with azd and Bicep",
                ],
                Technologies: [".NET\u00a010", "Blazor WASM", "MudBlazor", "PostgreSQL", "Azure Service Bus", "Redis", "YARP", "Auth0", ".NET Aspire", "OpenTelemetry", "Azure OpenAI"],
                Decisions:
                [
                    new("Result<T> instead of exceptions",
                        "Errors are part of the contract: handlers consistently return a Result<T>. Exceptions are reserved for truly exceptional cases."),
                    new("One database per service",
                        "Each of the ten services has its own PostgreSQL database. There are no shared tables, which keeps the boundaries between services clear."),
                    new("Outbox/inbox via Azure Service Bus",
                        "Orders, payments, invoices and notifications are processed through asynchronous events. The outbox/inbox pattern ensures that messages are neither lost nor processed twice."),
                    new("YARP gateway with BFF",
                        "A YARP gateway with a backend-for-frontend handles all requests from the Blazor WASM frontend. Authentication runs through Auth0."),
                    new("Quality checks in CI",
                        "Every pull request runs automated tests with a coverage report. CodeQL, Gitleaks and Trivy check for vulnerabilities, secrets and misconfigurations."),
                    new("AI advisory agent",
                        "An agent based on Azure OpenAI searches products and reads the cart and orders. It uses a custom MCP server that calls the services through the API gateway."),
                    new("AI setup for development",
                        "Dedicated agents for Claude Code handle planning, implementation, tests and review, and rules apply depending on the file path. A hook checks edited C# and Razor files and reports violations of key conventions."),
                ]),
        ],
        Focus:
        [
            new("AI setup in the repository",
                "Each agent has a clear responsibility and fixed rules. Recurring procedures are ready to use as skills, and " +
                "subagents take on subtasks. The setup lives next to the code in the repository and applies to everyone on the team."),
            new("GitHub Agentic Workflows",
                "I build workflows for a GitHub organization in which an AI agent does part of the work. Its instructions are " +
                "written in plain language in a Markdown file and run on GitHub\u00a0Actions. The agent can only change what has been " +
                "approved beforehand."),
            new("Spec-driven development",
                "I write the specification before the code. It sets out what is to be built and when it counts as done. The plan " +
                "and the tasks follow from it, and only then does the agent write code."),
            new("AI agents & MCP",
                "I develop AI agents with Azure OpenAI and integrate them into .NET applications. Through custom MCP servers, " +
                "they access the application’s data and functions."),
            new("Architecture & migration",
                "I structure systems that have grown over time into clearly separated services, define data flows and interfaces, " +
                "and support the migration to current platforms, at present from .NET\u00a04.8 to .NET\u00a010 MAUI."),
            new("Cloud-native .NET & Azure",
                "I develop microservices with .NET and .NET Aspire that are built as Docker containers with GitHub Actions and " +
                "run on Azure Container Apps."),
        ],
        SkillGroups:
        [
            new("AI & agentic development", ["Claude Code", "GitHub Copilot", "Agents, Skills & Rules", "GitHub Agentic Workflows", "Spec-Driven Development", "MCP", "Microsoft Agent Framework", "Azure OpenAI"]),
            new("Backend", ["C#", ".NET\u00a04.8\u00a0–\u00a010", ".NET MAUI", ".NET Aspire", "Java\u00a017", "Java EE", "SQL", "REST APIs"]),
            new("Frontend & web", ["Blazor", "Vue.js", "JSF", "HTML/CSS"]),
            new("Cloud & methods", ["Azure", "AWS", "Docker", "GitHub Actions", "Microservices", "Scrum", "Git"]),
            new("Languages", ["German (native)", "English (proficient)"]),
        ],
        Headlines: new(
            About: "About",
            Career: "Career",
            Projects: "Projects",
            Library: "*Library.* Presentations and documents to download.",
            Focus: "*Focus.* What I work on.",
            Skills: "*Tech specs.* What I work with.",
            Contact: "*Write to me.* I usually reply within 24 hours."),
        Library: new(
            PageTitle: "Library",
            Description: "Presentations and documents by Moritz Waldau on software architecture, .NET and Azure. Free to download.",
            All: "All",
            ShowAll: "View all documents",
            FilterLabel: "Filter by type",
            Presentations: "Presentations",
            Documents: "Documents",
            Download: "Download",
            Open: "Open in browser",
            NewTab: "new tab",
            Pages: "pages",
            Slides: "slides",
            Empty: "Nothing here yet. The first documents will follow.",
            GermanLanguage: "German",
            EnglishLanguage: "English"),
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
            NavProjects: "Projects",
            NavLibrary: "Library",
            NavTech: "Tech",
            NavContact: "Contact",
            NavLabel: "Main navigation",
            MenuOpen: "Open menu",
            SkipLink: "Skip to content",
            ThemeToggleLabel: "Toggle light/dark mode",
            LanguageToggleLabel: "Sprache wechseln / Switch language",
            FooterLabel: "Legal and profiles",
            ImpressumLabel: "Imprint (German)",
            DatenschutzLabel: "Privacy Policy (German)",
            NotFoundTitle: "Page not found",
            NotFoundLead: "The requested page does not exist or has been moved.",
            NotFoundHome: "Back to home",
            NotFoundProjects: "View projects",
            HeroCtaContact: "Get in touch",
            HeroCtaProjects: "View projects",
            ViewOnGitHub: "Code on GitHub",
            ProjectDetailMore: "Architecture and decisions",
            ProjectDetailBack: "Back to projects",
            ProjectDetailTechStack: "Technologies",
            ProjectDetailDocuments: "Project documents",
            CaseArchitecture: "Architecture",
            CaseDecisions: "Decisions"));
}

public sealed record SkillGroup(string Title, string[] Skills);

/// <summary>Leistungsschwerpunkt für die Sektion „Schwerpunkte".</summary>
public sealed record FocusArea(string Title, string Text);

/// <summary>Kundenprojekt „4.8 → 10"; <paramref name="From"/>/<paramref name="To"/> beschriften die Versionen.</summary>
public sealed record ModernizationProject(string Statement, string Text, string From, string To);

/// <summary>Kundenprojekt mit Punktfeld; <paramref name="Number"/> steht im Feld, je Punkt ein Nutzer.</summary>
public sealed record PortalProject(string Number, string Caption, string Statement, string Text);

/// <summary>Eigenes Open-Source-Projekt (GitHub) für die Startseite und die Seite unter /projekte/{Slug}.</summary>
public sealed record FeaturedProject(
    string Title,
    string Slug,
    string RepoUrl,
    string Claim,
    string Description,
    string TraceTitle,
    string TraceLegend,
    IReadOnlyList<TitledText> TraceSteps,
    string Context,
    string[] Highlights,
    string[] Technologies,
    IReadOnlyList<TitledText> Decisions);

/// <summary>Kurzer Titel mit erklärendem Satz (Ablaufschritte, Architekturentscheidungen).</summary>
public sealed record TitledText(string Title, string Text);

/// <summary>
/// Station im Werdegang, älteste zuerst. <paramref name="Start"/>/<paramref name="End"/> bestimmen
/// das Glied auf der Zeitachse; ohne Ende läuft es über heute hinaus.
/// </summary>
public sealed record CvEntry(
    string Period,
    string Role,
    string ShortName,
    string Organization,
    string Description,
    DateOnly Start,
    DateOnly? End = null);

/// <summary>Überschriften der Sektionen — hier zentral pflegen statt in den Komponenten.</summary>
public sealed record HeadlineContent(
    string About,
    string Career,
    string Projects,
    string Library,
    string Focus,
    string Skills,
    string Contact);

/// <summary>Beschriftungen im Bereich „Wissen".</summary>
public sealed record LibraryContent(
    string PageTitle,
    string Description,
    string All,
    string ShowAll,
    string FilterLabel,
    string Presentations,
    string Documents,
    string Download,
    string Open,
    string NewTab,
    string Pages,
    string Slides,
    string Empty,
    string GermanLanguage,
    string EnglishLanguage);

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
    string NavProjects,
    string NavLibrary,
    string NavTech,
    string NavContact,
    string NavLabel,
    string MenuOpen,
    string SkipLink,
    string ThemeToggleLabel,
    string LanguageToggleLabel,
    string FooterLabel,
    string ImpressumLabel,
    string DatenschutzLabel,
    string NotFoundTitle,
    string NotFoundLead,
    string NotFoundHome,
    string NotFoundProjects,
    string HeroCtaContact,
    string HeroCtaProjects,
    string ViewOnGitHub,
    string ProjectDetailMore,
    string ProjectDetailBack,
    string ProjectDetailTechStack,
    string ProjectDetailDocuments,
    string CaseArchitecture,
    string CaseDecisions);
