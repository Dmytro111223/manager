using Avalonia;
using System;
using System.Globalization;

namespace manager;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Принудительно ставим польский язык (календарь, валюта zł)
        var culture = new CultureInfo("pl-PL");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace(); // <--- Точка с запятой теперь здесь. UseLiveCharts УБРАЛИ.
}