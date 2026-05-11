namespace DevAssistAIDemo.Core.Contracts;

public sealed class AssistantErrorContract
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}
