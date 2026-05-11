namespace DevAssistAIDemo.Core.Entities;

public sealed class PromptHistory
{
    public Guid Id { get; set; }
    public string UserPrompt { get; set; } = string.Empty;
    public string AssistantResponse { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public int PromptTokens { get; set; }
    public int CompletionTokens { get; set; }
}
