using DmmdzzAssetStudioMAUI.Pages;

namespace DmmdzzAssetStudioMAUI;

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

        builder.Services.AddSingleton<AppListPage>();
        builder.Services.AddSingleton<LogPage>();
        return builder.Build();
    }
}
