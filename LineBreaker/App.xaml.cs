using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using Serilog;

namespace LineBreaker;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        string logPath = Path.Combine(AppContext.BaseDirectory, "logs", "log.txt");
        
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(logPath)
            .CreateLogger();
        
        Log.Information("App started");
        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}