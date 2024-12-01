using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace IV.CouchDbReplicationMonitor {
    public class Program {
        public static void Main(string[] args) {
            var serviceName = "Couch Db RepliMon";
            if (args.Length > 0) {
                serviceName += "-" + args[0];
            }

            // Build configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables() // Ensure environment variables are read
            .Build();

            var baseDirEnvVar = serviceName.Replace(" ", "") + "BaseDir";
            Environment.SetEnvironmentVariable(baseDirEnvVar, AppContext.BaseDirectory);

            // Expand environment variables in Serilog settings
            ExpandEnvironmentVariablesInSerilogConfig(configuration);

            // Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try {
                Log.Information("Starting up");

                var host = Host.CreateDefaultBuilder(args)
                    .UseWindowsService()
                    .UseSerilog() // Use Serilog for logging
                    .ConfigureServices((hostContext, services) => {
                        // Bind the "Settings" section to the AppSettings static class
                        //var settingsSection = hostContext.Configuration.GetSection("Settings");
                        //settingsSection.Bind(typeof(AppSettings));

                        services.Configure<AppSettings>(hostContext.Configuration.GetSection("Settings"));

                        services.AddHostedService<Worker>();
                    })
                    .Build();

                host.Run();
            }
            catch (Exception ex) {
                Log.Fatal(ex, "Application start-up failed");
            }
            finally {
                Log.CloseAndFlush();
            }
        }

        private static void ExpandEnvironmentVariablesInSerilogConfig(IConfigurationRoot configuration) {
            var writeToSection = configuration.GetSection("Serilog:WriteTo");

            foreach (var writeTo in writeToSection.GetChildren()) {
                var args = writeTo.GetSection("Args");
                var path = args["path"];
                if (!string.IsNullOrEmpty(path)) {
                    args["path"] = Environment.ExpandEnvironmentVariables(path);
                }
            }
        }
    }
}



//Log.Logger = new LoggerConfiguration()
//    .WriteTo.File("Logs\\log-.txt", rollingInterval: RollingInterval.Day)
//    .CreateLogger();

//IHost host = Host.CreateDefaultBuilder(args)
//    .UseSerilog()
//    .UseWindowsService()
//    .ConfigureServices(services => {
//        services.AddHostedService<Worker>();
//    })
//    .Build();

//await host.RunAsync();