namespace DevAssistAIDemo.Core.Abstractions;

public interface IOpenAiGateway
{
    Task<string?> CreateCompletionAsync(
        string modelName,
        decimal temperature,
        int maxOutputTokens,
        string systemInstruction,
        string userPrompt,
        CancellationToken cancellationToken);
}
