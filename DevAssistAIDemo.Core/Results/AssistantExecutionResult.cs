using DevAssistAIDemo.Core.Contracts;

namespace DevAssistAIDemo.Core.Results;

public sealed class AssistantExecutionResult
{
    public bool IsSuccess { get; private init; }
    public AssistantReplyContract? Reply { get; private init; }
    public AssistantErrorContract? Error { get; private init; }

    public static AssistantExecutionResult Success(AssistantReplyContract reply) =>
        new()
        {
            IsSuccess = true,
            Reply = reply
        };

    public static AssistantExecutionResult Failure(string code, string message) =>
        new()
        {
            IsSuccess = false,
            Error = new AssistantErrorContract
            {
                Code = code,
                Message = message
            }
        };
}
