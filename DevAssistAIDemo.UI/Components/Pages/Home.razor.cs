using DevAssistAIDemo.Core.Contracts;
using DevAssistAIDemo.UI.Services;
using Markdig;
using Microsoft.AspNetCore.Components;

namespace DevAssistAIDemo.UI.Components.Pages;

public partial class Home : ComponentBase
{
    private const int MaxHistoryItems = 8;
    private static readonly MarkdownPipeline MarkdownPipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .DisableHtml()
        .Build();

    [Inject] public required AssistantApiClient AssistantApiClient { get; init; }

    public string PromptText { get; set; } = string.Empty;
    public string ReplyText { get; private set; } = string.Empty;
    public string ReplyHtml { get; private set; } = string.Empty;
    public string ReplyModelName { get; private set; } = string.Empty;
    public DateTimeOffset ReplyCreatedAtUtc { get; private set; }
    public string ErrorText { get; private set; } = string.Empty;
    public bool IsLoading { get; private set; }
    public bool HasRenderedContent { get; private set; }
    public IReadOnlyList<string> Highlights { get; private set; } = [];
    public IReadOnlyList<HistoryEntry> History { get; private set; } = [];
    public bool IsHistoryVisible { get; private set; }
    public bool HasError => string.IsNullOrWhiteSpace(ErrorText) is false;
    public bool HasReply => string.IsNullOrWhiteSpace(ReplyText) is false;
    public bool HasHistory => History.Count > 0;
    public bool IsSendDisabled => IsLoading || string.IsNullOrWhiteSpace(PromptText);

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender is false) return;
        await Task.Delay(220);
        HasRenderedContent = true;
        StateHasChanged();
    }

    public async Task SendPromptAsync()
    {
        if (string.IsNullOrWhiteSpace(PromptText)) return;
        await ExecutePromptAsync(PromptText);
    }

    public void ToggleHistory()
    {
        IsHistoryVisible = !IsHistoryVisible;
    }

    private async Task ExecutePromptAsync(string prompt)
    {
        IsLoading = true;
        ErrorText = string.Empty;
        StateHasChanged();

        try
        {
            var response = await AssistantApiClient.PromptAsync(prompt, CancellationToken.None);
            ApplyReply(response);
            AddHistoryItem(prompt, response);
        }
        catch
        {
            ReplyText = string.Empty;
            ReplyHtml = string.Empty;
            ReplyModelName = string.Empty;
            ReplyCreatedAtUtc = default;
            Highlights = [];
            ErrorText = "The assistant is temporarily unavailable. Please try again.";
        }
        finally
        {
            IsLoading = false;
            StateHasChanged();
        }
    }

    private void ApplyReply(AssistantReplyContract response)
    {
        ReplyText = response.ResponseText;
        ReplyHtml = Markdown.ToHtml(ReplyText, MarkdownPipeline);
        ReplyModelName = response.ModelName;
        ReplyCreatedAtUtc = response.CreatedAtUtc;
        Highlights = response.Highlights;
    }

    private void AddHistoryItem(string prompt, AssistantReplyContract response)
    {
        var history = History.ToList();
        history.Insert(0, new HistoryEntry(
            prompt.Trim(),
            Markdown.ToHtml(response.ResponseText, MarkdownPipeline),
            response.ModelName,
            response.CreatedAtUtc));

        if (history.Count > MaxHistoryItems)
            history.RemoveRange(MaxHistoryItems, history.Count - MaxHistoryItems);

        History = history;
    }

    public sealed record HistoryEntry(
        string Prompt,
        string ReplyHtml,
        string ModelName,
        DateTimeOffset CreatedAtUtc);
}
