using Microsoft.Extensions.Logging;
using JournalApp.Services;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace JournalApp
{
    public static class MauiProgram
    {
        [STAThread]
        public static void Main(string[] args)
        {
            CreateMauiApp();
        }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Register services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<AnalyticsService>();
            builder.Services.AddSingleton<ExportService>();
            builder.Services.AddSingleton<AuthService>();

           builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            var mauiApp = builder.Build();

            try
            {
             

                // Initialize DatabaseService after the MauiApp is built so platform APIs
                // (like FileSystem.AppDataDirectory) are available and the database
                // connection is created before components/services depend on it.
                try
                {
                    //var databaseService1 = mauiApp.Services.GetService<DatabaseService>();
                    var databaseService = mauiApp.Services.GetService<DatabaseService>();
                    if (databaseService != null)
                    {
                        // Call synchronously to ensure initialization completes before returning
                        databaseService.InitializeAsync().GetAwaiter().GetResult();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Database initialization failed: {ex}");
                    // Decide whether to rethrow or continue; for now continue so app can surface errors.
                }
             //   var mauiApp = builder.Build();
                return mauiApp;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                throw;
            }
            

        }
    }
}
