using DevAssistAIDemo.Core.Entities;

namespace DevAssistAIDemo.Core.Abstractions;

public interface IAssistantSettingsRepository
{
    Task<AssistantSettings?> GetActiveAsync(CancellationToken cancellationToken);
}
