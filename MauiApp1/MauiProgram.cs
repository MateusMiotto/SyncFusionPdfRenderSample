using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;
using CommunityToolkit.Maui;
using MauiApp1.ViewModels;
using MauiApp1.Views;

namespace MauiApp1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddTransient<PdfValidPage>();
            builder.Services.AddTransient<PdfCorruptedPage>();
            builder.Services.AddTransient<PdfPasswordPage>();


            builder.Services.AddTransient<PdfValidViewModel>();
            builder.Services.AddTransient<PdfCorruptedViewModel>();
            builder.Services.AddTransient<PdfPasswordViewModel>();

            return builder.Build();
        }
    }
}
