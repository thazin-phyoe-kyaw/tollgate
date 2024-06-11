using IV.NetworkMonitor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Diagnostics;

var serviceName = "IV.NetworkMonitor";
if (args.Length > 0) {
    serviceName += "-" + args[0];
}

Console.WriteLine(Directory.GetCurrentDirectory());
var baseDirEnvVar = serviceName.Replace(" ", "") + "BaseDir";
Environment.SetEnvironmentVariable(baseDirEnvVar, AppContext.BaseDirectory);
Serilog.Debugging.SelfLog.Enable(msg => Debug.WriteLine(msg));
Serilog.Debugging.SelfLog.Enable(Console.Error);

try {
    var host = Host.CreateDefaultBuilder(args)
        .UseWindowsService(configure => configure.ServiceName = serviceName)
        .ConfigureAppConfiguration((hostContext, config) => {
            config.SetBasePath(AppContext.BaseDirectory);
            config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            config.AddCommandLine(args);
        })
        .UseSerilog((hostContext, services, configuration) => {
            configuration
                .ReadFrom.Configuration(hostContext.Configuration)
                .Enrich.FromLogContext();
        })
        .ConfigureServices((hostContext, services) => {
            IConfiguration configuration = hostContext.Configuration;

            var options = configuration.GetSection("Settings").Get<AppSettings>();

            services.AddSingleton(options);

            services.AddHostedService<Worker>();
        })
        .Build();

    await host.RunAsync();
}
catch (Exception ex) {
    // Handle exceptions that might occur during startup
    Serilog.Log.Fatal(ex, "Host terminated unexpectedly");
}
finally {
    // Ensure the logger is flushed and disposed
    Serilog.Log.CloseAndFlush();
}
