# DevAssistAIDemo

DevAssist is a technical AI assistant built as a practical demonstration of how modern AI features can be integrated into a real software product using `.NET MAUI Blazor Hybrid`, `ASP.NET Core Web API`, `Entity Framework Core`, `SQL Server`, and `OpenAI`.

The project was designed not as a generic chatbot, but as a structured engineering assistant capable of supporting software architecture discussions, implementation planning, technical productivity, and development-focused workflows.

Instead of relying on direct frontend-to-model communication, the solution uses a backend-controlled architecture that manages prompt shaping, domain validation, persistence, and response formatting. This creates a more maintainable and production-oriented foundation.

---

# Setup

## 1. Configure `appsettings.json`

Before launching the backend, update the required configuration values:

```json id="e3z95s"
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_PATH"
  },
  "OpenAi": {
    "ApiKey": "YOUR_KEY",
    "Endpoint": "https://api.openai.com/v1/chat/completions",
    "DefaultModel": "gpt-4o-mini",
    "Temperature": 0.3,
    "MaxOutputTokens": 700
  },
  "AssistantDomain": {
    "AllowedDomains": [ "architecture", "ux", "dotnet", "enterprise" ]
  }
}
```

Replace:

* `YOUR_PATH` with your SQL Server connection string
* `YOUR_KEY` with your OpenAI API key

---

## 2. Apply database migrations

From the solution root, update the database:

```bash id="o8lh3k"
dotnet ef database update --project DevAssistAIDemo.Infrastructure --startup-project DevAssistAIDemo.API
```

If the initial migration has not yet been created:

```bash id="6w0h9m"
dotnet ef migrations add InitialCreate --project DevAssistAIDemo.Infrastructure --startup-project DevAssistAIDemo.API
dotnet ef database update --project DevAssistAIDemo.Infrastructure --startup-project DevAssistAIDemo.API
```

---

## 3. Run the backend API

```bash id="r4fuvz"
dotnet run --project DevAssistAIDemo.API
```

---

## 4. Launch the MAUI client

Open the solution in Visual Studio and run the `DevAssistAIDemo.UI` project.

---

# Important Note

For demonstration purposes, OpenAI settings are configured through `appsettings.json`, but for real deployments sensitive credentials should always be secured through proper secret management solutions such as environment variables, Azure Key Vault, AWS Secrets Manager, or CI/CD-managed secrets.

---

# Technology Stack

This project combines:

* `.NET MAUI`
* `Blazor Hybrid`
* `ASP.NET Core Web API`
* `Entity Framework Core`
* `SQL Server`
* `OpenAI API`
* `Markdig`

---

# Project Purpose

DevAssist serves as a practical reference for developers who want to understand how AI assistants can be structured as maintainable software products rather than lightweight experimental demos.

It is especially useful as:

* an architecture reference,
* an AI integration example,
* a portfolio project,
* a foundation for future engineering productivity tools.

The overall implementation emphasizes long-term maintainability, security, backend orchestration, and realistic production practices.
