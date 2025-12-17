using De.Amaic.Shared;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;


// https://www.nuget.org/packages/Microsoft.Extensions.Hosting
using var host = new HostBuilder()
    .ConfigureLogging(loggingBuilder =>
    {
        // https://www.nuget.org/packages/Microsoft.Extensions.Logging
        loggingBuilder
        .AddConsole();
    })
    .ConfigureAppConfiguration((context, appConfig) =>
    {
        // https://www.nuget.org/packages/Microsoft.Extensions.Configuration
        appConfig
        .AddJsonFile("appsettings.json", optional: true)
        .AddEnvironmentVariables(prefix: "App_")
        .AddCommandLine(args);
    })
    .ConfigureServices((context, services) =>
    {
        // https://learn.microsoft.com/en-us/dotnet/core/extensions/options
        services.Configure<OpenAIOptions>(context.Configuration.GetSection(OpenAIOptions.SectionName));

        // https://www.nuget.org/packages/Microsoft.Extensions.Http
        services.AddHttpClient(Globals.HttpClientFactory_OpenAIClient, (services, client) =>
        {
            var openAIOptions = services.GetRequiredService<IOptions<OpenAIOptions>>().Value;

            client.BaseAddress = new Uri(openAIOptions.BaseUrl);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAIOptions.ApiKey}");
        });
    })
    .Build();



host.Start();

host.WaitForShutdown();
