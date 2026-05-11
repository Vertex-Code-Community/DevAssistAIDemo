using Microsoft.Extensions.Logging;
using DevAssistAIDemo.UI.Services;

namespace DevAssistAIDemo.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddScoped(_ =>
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5164/")
            };
            return new AssistantApiClient(httpClient);
        });

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
