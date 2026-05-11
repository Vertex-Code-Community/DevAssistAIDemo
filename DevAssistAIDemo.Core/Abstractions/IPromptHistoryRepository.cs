using DevAssistAIDemo.Core.Entities;

namespace DevAssistAIDemo.Core.Abstractions;

public interface IPromptHistoryRepository
{
    Task AddAsync(PromptHistory promptHistory, CancellationToken cancellationToken);
}
