using Microsoft.Extensions.Configuration;

namespace TollLaneBootstrapper {
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            var config = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: true)
               .Build();

            var appSettings = config.GetSection("TollLane").Get<AppSettings>();
            AppState.Instance.ApplyAppSettings(appSettings);

            ApplicationConfiguration.Initialize();

            ProcessHelper.RunApplication();
            Application.Run(new MainForm());
        }
    }
}