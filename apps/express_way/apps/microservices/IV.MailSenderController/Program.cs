using System.Diagnostics;
using IV.MailSenderController;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

var serviceName = "MailSender Controller";
if (args.Length > 0)
{
    serviceName += "-" + args[0];
}
Console.WriteLine(Directory.GetCurrentDirectory());
var baseDirEnvVar = serviceName.Replace(" ", "") + "BaseDir";
Environment.SetEnvironmentVariable(baseDirEnvVar, AppContext.BaseDirectory);
Serilog.Debugging.SelfLog.Enable(msg => Debug.WriteLine(msg));
Serilog.Debugging.SelfLog.Enable(Console.Error);

IHost host = Host.CreateDefaultBuilder(args)
    .UseWindowsService(configure => configure.ServiceName = serviceName)
    .ConfigureAppConfiguration((hostContext, config) => {
        config.SetBasePath(System.AppContext.BaseDirectory);
        config.AddJsonFile("appsettings.json", false, true);
        config.AddCommandLine(args);
    })
    .ConfigureLogging(loggingBuilder => {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(System.AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();
        loggingBuilder.AddSerilog(logger, dispose: true);
    })
    .ConfigureServices((hostContext, services) => {
        IConfiguration configuration = hostContext.Configuration;

        var options = configuration.GetSection("Settings").Get<AppSettings>();
        AppState.Instance.ApplyAppSettings(options);

        services.AddSingleton(options);

        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
