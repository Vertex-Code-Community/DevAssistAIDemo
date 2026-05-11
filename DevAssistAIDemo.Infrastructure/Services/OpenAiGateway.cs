using System.Net.Http.Json;
using System.Text.Json;
using DevAssistAIDemo.Core.Abstractions;
using DevAssistAIDemo.Core.Options;
using Microsoft.Extensions.Options;

namespace DevAssistAIDemo.Infrastructure.Services;

public sealed class OpenAiGateway(HttpClient httpClient, IOptions<OpenAiOptions> options) : IOpenAiGateway
{
    public async Task<string?> CreateCompletionAsync(
        string modelName,
        decimal temperature,
        int maxOutputTokens,
        string systemInstruction,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        httpClient.DefaultRequestHeaders.Authorization = new("Bearer", options.Value.ApiKey);
        var request = new
        {
            model = modelName,
            temperature,
            max_tokens = maxOutputTokens,
            messages = new[]
            {
                new { role = "system", content = systemInstruction },
                new { role = "user", content = userPrompt }
            }
        };

        var response = await httpClient.PostAsJsonAsync(options.Value.Endpoint, request, cancellationToken);
        if (response.IsSuccessStatusCode is false) return null;
        
        var payload = await response.Content.ReadAsStringAsync(cancellationToken);
        
        return TryReadMessage(payload);
    }

    private static string? TryReadMessage(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        if (document.RootElement.TryGetProperty("choices", out var choices) is false) return null;
        if (choices.ValueKind is not JsonValueKind.Array || choices.GetArrayLength() is 0) return null;
        
        var first = choices[0];
        
        if (first.TryGetProperty("message", out var message) is false) return null;
        if (message.TryGetProperty("content", out var content) is false) return null;
        
        return content.GetString();
    }
}
