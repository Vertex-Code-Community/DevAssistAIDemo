namespace DevAssistAIDemo.Core.Contracts;

public sealed class AssistantRequestContract
{
    public string Prompt { get; init; } = string.Empty;
    public string Domain { get; init; } = string.Empty;
    public string? ModelOverride { get; init; }
}
