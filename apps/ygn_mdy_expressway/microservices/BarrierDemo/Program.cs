// See https://aka.ms/new-console-template for more information
using IV.BarrierController;
using IV.Dingtian;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;

class Program {
    static void Main(string[] args) {

        var ipAddress = "192.169.100.100";
        if (args.Length > 0) {
            ipAddress = args[0];
        }

        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Set up a DI container
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection, configuration, ipAddress);

        // Build the service provider
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();


        var controller = serviceProvider.GetService<ExpressWayBarrierControllerWithDingTian>();


        logger.LogInformation("Relay Demo starting...");

        Ping pinger = new();

        var pingReply = pinger.Send(ipAddress);
        if (pingReply.Status == IPStatus.Success) {

            logger.LogInformation("Press enter to open the barrier...");
            Console.ReadLine();

            controller?.Open();

            logger.LogInformation("Press enter to close the barrier...");
            Console.ReadLine();

            controller?.Close();
        }
        else {
            logger.LogInformation("Cannot detect host ...");
        }


        Console.WriteLine("Relay Demo finished.");
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration, string ipAddress) {
        // Configure logging
        services.AddLogging(configure => {
            configure.AddConfiguration(configuration.GetSection("Logging"))
                     .AddConsole();
        })
        //services.AddLogging(configure => configure.AddConsole())
                .AddTransient<ExpressWayBarrierControllerWithDingTian>()
                .AddTransient<DingtianController>();

        // Configure the parameters for ExpressWayBarrierControllerWithDingTian
        services.AddTransient(provider => {
            var logger = provider.GetRequiredService<ILogger<DingtianController>>();
            return new ExpressWayBarrierControllerWithDingTian(
                logger,
                "1", // openRelayNo
                "2", // closeRelayNo
                ipAddress, // ipaddress
                6001 // port
            );
        });
    }
}