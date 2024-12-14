using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls;
#if ANDROID
using FoolCam.Platforms.Android.Views;
using FoolCam.Platforms.Android.Handlers;
#elif IOS
using FoolCam.Platforms.iOS.Views;
using FoolCam.Platforms.iOS.Handlers;
#endif

namespace FoolCam
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.ConfigureMauiHandlers(handlers =>
            {
#if ANDROID
                handlers.AddHandler<AndroidCameraView,AndroidCameraViewHandler>();
#elif IOS
                handlers.AddHandler<iOSCameraView,iOSCameraViewHandler>();
#endif
            });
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

            return builder.Build();
        }
    }
}
