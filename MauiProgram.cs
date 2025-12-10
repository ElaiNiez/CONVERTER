using Microsoft.Extensions.Logging;
using UNITCONVERTER.ViewModel;

namespace UNITCONVERTER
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

                    fonts.AddFont("SuperWinter.ttf", "winter");

                });
#if DEBUG
            builder.Logging.AddDebug();
#endif
          
            return builder.Build();
        }
    }
}
