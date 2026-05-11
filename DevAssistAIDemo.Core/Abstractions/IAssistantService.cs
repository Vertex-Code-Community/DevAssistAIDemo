using DevAssistAIDemo.Core.Contracts;
using DevAssistAIDemo.Core.Results;

namespace DevAssistAIDemo.Core.Abstractions;

public interface IAssistantService
{
    Task<AssistantExecutionResult> ExecuteAsync(AssistantRequestContract request, CancellationToken cancellationToken);
}
