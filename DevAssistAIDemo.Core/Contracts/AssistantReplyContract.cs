namespace DevAssistAIDemo.Core.Contracts;

public sealed class AssistantReplyContract
{
    public string ResponseText { get; init; } = string.Empty;
    public IReadOnlyList<string> Highlights { get; init; } = [];
    public IReadOnlyList<string> SuggestedActions { get; init; } = [];
    public string ModelName { get; init; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; init; }
}
