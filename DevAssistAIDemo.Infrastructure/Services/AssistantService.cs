using DevAssistAIDemo.Core.Abstractions;
using DevAssistAIDemo.Core.Contracts;
using DevAssistAIDemo.Core.Entities;
using DevAssistAIDemo.Core.Options;
using DevAssistAIDemo.Core.Results;
using Microsoft.Extensions.Options;

namespace DevAssistAIDemo.Infrastructure.Services;

public sealed class AssistantService(
    IOpenAiGateway openAiGateway,
    IPromptHistoryRepository promptHistoryRepository,
    IAssistantSettingsRepository assistantSettingsRepository,
    IOptions<OpenAiOptions> openAiOptions,
    IOptions<AssistantDomainOptions> domainOptions) : IAssistantService
{
    public async Task<AssistantExecutionResult> ExecuteAsync(AssistantRequestContract request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt)) return AssistantExecutionResult.Failure("empty_prompt", "Prompt is required.");

        var settings = await assistantSettingsRepository.GetActiveAsync(cancellationToken);
        if (IsDomainAllowed(request.Domain, settings) is false) return AssistantExecutionResult.Failure("domain_not_allowed", "Domain is not allowed.");

        var modelName = request.ModelOverride ?? settings?.DefaultModelName ?? openAiOptions.Value.DefaultModel;
        var systemInstruction = settings?.SystemInstruction ?? "You are a precise enterprise AI assistant.";
        var temperature = settings?.Temperature ?? openAiOptions.Value.Temperature;
        var maxOutputTokens = settings?.MaxOutputTokens ?? openAiOptions.Value.MaxOutputTokens;

        var completion = await openAiGateway.CreateCompletionAsync(modelName, temperature, maxOutputTokens, systemInstruction, request.Prompt, cancellationToken);
        if (string.IsNullOrWhiteSpace(completion)) return AssistantExecutionResult.Failure("provider_error", "Assistant provider did not return content.");

        var reply = new AssistantReplyContract
        {
            ResponseText = completion,
            Highlights = BuildHighlights(completion),
            SuggestedActions = BuildSuggestedActions(request.Domain),
            ModelName = modelName,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        await promptHistoryRepository.AddAsync(
            new PromptHistory
            {
                Id = Guid.NewGuid(),
                UserPrompt = request.Prompt.Trim(),
                AssistantResponse = completion,
                Domain = request.Domain,
                ModelName = modelName,
                CreatedAtUtc = reply.CreatedAtUtc,
                PromptTokens = request.Prompt.Length / 4,
                CompletionTokens = completion.Length / 4
            },
            cancellationToken);

        return AssistantExecutionResult.Success(reply);
    }

    private bool IsDomainAllowed(string domain, AssistantSettings? settings)
    {
        var allowedDomains = ParseAllowedDomains(settings?.AllowedDomain);
        if (allowedDomains.Count is 0)
            allowedDomains = domainOptions.Value.AllowedDomains;

        if (allowedDomains.Count is 0) return true;
        return allowedDomains.Any(item => string.Equals(item, domain, StringComparison.OrdinalIgnoreCase));
    }

    private static IReadOnlyList<string> ParseAllowedDomains(string? allowedDomainCsv)
    {
        if (string.IsNullOrWhiteSpace(allowedDomainCsv))
            return [];

        return allowedDomainCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => string.IsNullOrWhiteSpace(item) is false)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static IReadOnlyList<string> BuildHighlights(string responseText) =>
        responseText.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => string.IsNullOrWhiteSpace(item) is false)
            .Take(3)
            .ToArray();

    private static IReadOnlyList<string> BuildSuggestedActions(string domain)
    {
        if (domain.Equals("architecture", StringComparison.OrdinalIgnoreCase))
            return ["Draft API boundaries", "Create data contracts", "Outline resiliency tests"];
        if (domain.Equals("ux", StringComparison.OrdinalIgnoreCase))
            return ["Review empty states", "Audit loading motion", "Validate accessibility contrast"];
        return ["Generate follow-up prompt", "Request implementation plan", "Store result as insight"];
    }
}
