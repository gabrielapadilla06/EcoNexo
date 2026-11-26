using Microsoft.Extensions.Logging;
using EcoNexoMobile.ViewModels;
using EcoNexoMobile.Views;

namespace EcoNexoMobile
{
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<GuardianpediaViewModel>();
            builder.Services.AddTransient<GuardianpediaPage>();

            return builder.Build();
        }
    }
}
