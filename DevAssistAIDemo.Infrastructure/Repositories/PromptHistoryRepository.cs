using DevAssistAIDemo.Core.Abstractions;
using DevAssistAIDemo.Core.Entities;
using DevAssistAIDemo.Infrastructure.Data;

namespace DevAssistAIDemo.Infrastructure.Repositories;

public sealed class PromptHistoryRepository(AssistantDbContext dbContext) : IPromptHistoryRepository
{
    public async Task AddAsync(PromptHistory promptHistory, CancellationToken cancellationToken)
    {
        dbContext.PromptHistories.Add(promptHistory);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
