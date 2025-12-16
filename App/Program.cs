using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


// https://www.nuget.org/packages/Microsoft.Extensions.Hosting
using var host = new HostBuilder()
    .ConfigureAppConfiguration(
        (context, appConfig) => appConfig
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddEnvironmentVariables(envConfig =>
        {
            envConfig.Prefix = "APP_";
        })
        .AddCommandLine(args)
    )
    .Build();

var configuration = host.Services.GetRequiredService<IConfiguration>();

var value = configuration["APP_mauri"];

host.Start();

host.WaitForShutdown();