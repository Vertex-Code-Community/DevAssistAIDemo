using DevAssistAIDemo.Core.Abstractions;
using DevAssistAIDemo.Core.Entities;
using DevAssistAIDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevAssistAIDemo.Infrastructure.Repositories;

public sealed class AssistantSettingsRepository(AssistantDbContext dbContext) : IAssistantSettingsRepository
{
    public Task<AssistantSettings?> GetActiveAsync(CancellationToken cancellationToken) =>
        dbContext.AssistantSettings.AsNoTracking().FirstOrDefaultAsync(item => item.IsActive, cancellationToken);
}
