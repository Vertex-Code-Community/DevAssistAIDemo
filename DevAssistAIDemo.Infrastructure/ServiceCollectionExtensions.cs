using DevAssistAIDemo.Core.Abstractions;
using DevAssistAIDemo.Infrastructure.Repositories;
using DevAssistAIDemo.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DevAssistAIDemo.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IAssistantService, AssistantService>();
        services.AddScoped<IPromptHistoryRepository, PromptHistoryRepository>();
        services.AddScoped<IAssistantSettingsRepository, AssistantSettingsRepository>();
        services.AddHttpClient<IOpenAiGateway, OpenAiGateway>();
        return services;
    }
}
