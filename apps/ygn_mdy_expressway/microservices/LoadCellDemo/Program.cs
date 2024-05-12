using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace LoadCellDemo {
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            //Application.Run(new MainForm());

            // Configure Serilog
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try {
                Log.Information("Starting application");

                // Set up dependency injection if needed
                var serviceProvider = new ServiceCollection()
                    .AddLogging(builder => {
                        builder.AddSerilog(dispose: true);
                    })
                    .BuildServiceProvider();

                // Example usage
                var logger = serviceProvider.GetRequiredService<ILogger<MainForm>>();

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm(logger));  // Pass ILogger to the form
            }
            catch (Exception ex) {
                Log.Fatal(ex, "An unhandled exception occurred.");
            }
            finally {
                Log.CloseAndFlush();
            }
        }
    }
}