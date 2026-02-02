using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using HotReloadStressTest.Services;
using HotReloadStressTest.ViewModels;
using HotReloadStressTest.Pages;

namespace HotReloadStressTest;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register services
        builder.Services.AddSingleton<IDataDownloadService, DataDownloadService>();
        builder.Services.AddSingleton<IImageProcessingService, ImageProcessingService>();
        builder.Services.AddSingleton<ICacheService, CacheService>();
        builder.Services.AddSingleton<IAnalyticsService, AnalyticsService>();
        builder.Services.AddSingleton<INetworkMonitorService, NetworkMonitorService>();
        builder.Services.AddSingleton<ICompressionService, CompressionService>();
        builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
        builder.Services.AddSingleton<ILoggerService, LoggerService>();

        // Register ViewModels
        builder.Services.AddTransient<BackgroundTasksViewModel>();

        // Register Pages
        builder.Services.AddTransient<BackgroundTasksPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
