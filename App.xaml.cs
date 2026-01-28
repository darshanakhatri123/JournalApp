using Microsoft.Extensions.DependencyInjection;
using JournalApp.Services;

namespace JournalApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new MainPage();
        }

        protected override async void OnStart()
        {
            base.OnStart();

            // Initialize database after app is fully started
            var databaseService = IPlatformApplication.Current?.Services?.GetService<DatabaseService>();
            if (databaseService != null)
            {
                try
                {
                    await databaseService.InitializeAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to initialize database: {ex.Message}");
                }
            }
        }
    }
}
