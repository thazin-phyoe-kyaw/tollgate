using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace NetworkMonitor {
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            ApplicationConfiguration.Initialize();


            var services = new ServiceCollection();
            ConfigureServices(services);

            var serviceProvider = services.BuildServiceProvider();
            var form = serviceProvider.GetRequiredService<MainForm>();

            Application.Run(form);
        }

        private static void ConfigureServices(IServiceCollection services) {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.Configure<AppSettings>(configuration.GetSection("Settings"));
            services.AddSingleton(s => s.GetRequiredService<IOptions<AppSettings>>().Value);
            services.AddTransient<MainForm>();
        }
    }
}