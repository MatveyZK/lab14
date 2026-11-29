using Microsoft.Extensions.Logging;
using lab14.Services;

namespace lab14;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // РЕГИСТРАЦИЯ СЕРВИСОВ
        builder.Services.AddSingleton<ApiService>(); // Добавляем ApiService
        builder.Services.AddSingleton<MainPage>();   // Регистрируем страницу

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}