namespace DevAssistAIDemo.Core.Options;

public sealed class OpenAiOptions
{
    public const string SectionName = "OpenAi";
    public string ApiKey { get; init; } = string.Empty;
    public string Endpoint { get; init; } = "https://api.openai.com/v1/chat/completions";
    public string DefaultModel { get; init; } = "gpt-4o-mini";
    public decimal Temperature { get; init; } = 0.3m;
    public int MaxOutputTokens { get; init; } = 700;
}
