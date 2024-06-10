// See https://aka.ms/new-console-template for more information
using IV.BarrierController;
using IV.Dingtian;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

class Program {
    static void Main(string[] args) {

        var ipAddress = "192.169.100.100";
        if (args.Length > 0) {
            ipAddress = args[0];
        }

        // Set up a DI container
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection, ipAddress);

        // Build the service provider
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var controller = serviceProvider.GetService<ExpressWayBarrierControllerWithDingTian>();


        Console.WriteLine("Relay Demo starting...");

        Console.WriteLine("Press enter to open the barrier...");
        Console.ReadLine();

        controller?.Open();

        Console.WriteLine("Press enter to close the barrier...");
        Console.ReadLine();

        controller?.Close();


        Console.WriteLine("Relay Demo finished.");
    }

    private static void ConfigureServices(IServiceCollection services, string ipAddress) {
        // Configure logging
        services.AddLogging(configure => configure.AddConsole())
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