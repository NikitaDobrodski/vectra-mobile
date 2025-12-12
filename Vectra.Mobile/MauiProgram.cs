using Microsoft.Extensions.Logging;

namespace Vectra.Mobile
{
    public static class MauiProgram
    {
        /// <summary>
        /// Это точка входа для приложения.
        /// </summary>
        /// <returns></returns>
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); // добавляем шрифт
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"); // добавляем шрифт
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
