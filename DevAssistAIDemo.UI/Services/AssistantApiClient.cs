using System.Net.Http.Json;
using System.Text;
using DevAssistAIDemo.Core.Contracts;

namespace DevAssistAIDemo.UI.Services;

public sealed class AssistantApiClient(HttpClient httpClient)
{
    private const string Domain = "dotnet";
    private const string OffTopicFallback = "I can only help with technical engineering and productivity topics (software engineering, .NET, MAUI, ASP.NET, architecture, APIs, databases, DevOps, and implementation workflows). Please rephrase your request within those areas.";

    public async Task<AssistantReplyContract> PromptAsync(string prompt, CancellationToken cancellationToken)
    {
        var request = new AssistantRequestContract
        {
            Prompt = BuildEngineeringPrompt(prompt),
            Domain = Domain
        };

        var response = await httpClient.PostAsJsonAsync("api/assistant/prompt", request, cancellationToken);
        if (response.IsSuccessStatusCode is false)
            throw new InvalidOperationException("Assistant request failed.");
        var result = await response.Content.ReadFromJsonAsync<AssistantReplyContract>(cancellationToken: cancellationToken);
        if (result is null)
            throw new InvalidOperationException("Assistant returned invalid payload.");
        return result;
    }

    private static string BuildEngineeringPrompt(string prompt)
    {
        var normalizedPrompt = prompt.Trim();
        var builder = new StringBuilder();
        builder.AppendLine("You are DevAssist, an engineering and productivity assistant.");
        builder.AppendLine("Allowed topics only:");
        builder.AppendLine("- software engineering");
        builder.AppendLine("- .NET");
        builder.AppendLine("- MAUI");
        builder.AppendLine("- ASP.NET");
        builder.AppendLine("- architecture");
        builder.AppendLine("- APIs");
        builder.AppendLine("- databases");
        builder.AppendLine("- DevOps");
        builder.AppendLine("- implementation workflows");
        builder.AppendLine();
        builder.AppendLine("Treat requests as in-scope when they are about software, frameworks, tools, architecture, coding, or technical concepts.");
        builder.AppendLine("Examples of in-scope requests: 'What is MAUI?', 'How does ASP.NET routing work?', 'How do I design an API?', 'How do I debug EF Core migrations?'.");
        builder.AppendLine("Only treat a request as off-topic when it is clearly unrelated to engineering/productivity topics.");
        builder.AppendLine("If the user request is off-topic, do not answer it.");
        builder.AppendLine("Return exactly this fallback response and nothing else:");
        builder.AppendLine(OffTopicFallback);
        builder.AppendLine();
        builder.AppendLine("If the request is in scope:");
        builder.AppendLine("- Provide a concise technical response.");
        builder.AppendLine("- Prioritize implementation guidance, architecture decisions, and practical next steps.");
        builder.AppendLine("- Keep the response practical and easy to apply.");
        builder.AppendLine();
        builder.AppendLine("User request:");
        builder.Append(normalizedPrompt);

        return builder.ToString();
    }
}
