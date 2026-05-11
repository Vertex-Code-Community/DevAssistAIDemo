namespace DevAssistAIDemo.Core.Entities;

public sealed class AssistantSettings
{
    public Guid Id { get; set; }
    public string SystemInstruction { get; set; } = string.Empty;
    public string AllowedDomain { get; set; } = string.Empty;
    public string DefaultModelName { get; set; } = string.Empty;
    public decimal Temperature { get; set; }
    public int MaxOutputTokens { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
