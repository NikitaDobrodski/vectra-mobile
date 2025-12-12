using Microsoft.Extensions.Logging;
using Vectra.Mobile.ViewModels;
using Vectra.Mobile.Views;
using Vectra.Infrastructure.DependencyInjection;
using Microsoft.Maui.Storage;

namespace Vectra.Mobile;

public static class MauiProgram
{
    /// <summary>
    /// Точка входа MAUI-приложения.
    /// Здесь настраивается DI, шрифты и инфраструктура UI.
    /// </summary>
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

        // =========================
        // Dependency Injection
        // =========================

        // ViewModels
        builder.Services.AddTransient<VectorListViewModel>();

        // Views
        builder.Services.AddTransient<VectorListPage>();

        // =========================
        // Infrastructure (SQLite)
        // =========================

        var dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "vectra.db");

        builder.Services.AddInfrastructure(
            $"Data Source={dbPath}");

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}