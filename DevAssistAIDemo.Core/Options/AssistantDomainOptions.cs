namespace DevAssistAIDemo.Core.Options;

public sealed class AssistantDomainOptions
{
    public const string SectionName = "AssistantDomain";
    public IReadOnlyList<string> AllowedDomains { get; init; } = [];
}
