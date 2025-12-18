using De.Amaic.Shared;
using De.Amaic.Shared.Extensions;
using De.Amaic.Shared.Options;
using De.Amaic.Shared.Services;
using De.Amaic.Shared.Types;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;

var appInfo = AppInfo.GetAppInfo<Program>();

var sharedOtelResourceBuilder = 
    ResourceBuilder
    .CreateDefault()
    .AddService(serviceName: appInfo.Name, serviceVersion: appInfo.Version);

// https://www.nuget.org/packages/Microsoft.Extensions.Hosting
using var host = new HostBuilder()
    .ConfigureLogging((context, loggingBuilder) =>
    {
        // https://www.nuget.org/packages/Microsoft.Extensions.Logging
        loggingBuilder
        .AddConsole()
        // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
        .AddOpenTelemetry(otelLoggerOptions =>
        {
            otelLoggerOptions
            .SetResourceBuilder(sharedOtelResourceBuilder)
            // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
            .AddOtlpExporter(x => x.ConfigureExporter(context.Configuration));
        });
    })
    .ConfigureAppConfiguration((context, configBuilder) =>
    {
        // https://www.nuget.org/packages/Microsoft.Extensions.Configuration
        configBuilder
        .AddJsonFile("appsettings.json", optional: true)
        .AddEnvironmentVariables(prefix: "App_")
        .AddCommandLine(args);
    })
    .ConfigureServices((context, services) =>
    {
        // https://learn.microsoft.com/en-us/dotnet/core/extensions/options
        services.Configure<OtelOptions>(context.Configuration.GetSection(OtelOptions.SectionName));
        services.Configure<OpenAIOptions>(context.Configuration.GetSection(OpenAIOptions.SectionName));

        // https://www.nuget.org/packages/Microsoft.Extensions.Http
        services.AddHttpClient(Globals.HttpClientFactory_OpenAIClient, (services, client) =>
        {
            var openAIOptions = services.GetRequiredService<IOptions<OpenAIOptions>>().Value;

            client.BaseAddress = new Uri(openAIOptions.BaseUrl);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAIOptions.ApiKey}");
        });

        services
        .AddOpenTelemetry()
        .ConfigureResource(x => x.SetResourceBuilder(sharedOtelResourceBuilder))
        .WithTracing(tracerProviderBuilder =>
        {
            tracerProviderBuilder
            // https://www.nuget.org/packages/OpenTelemetry.Instrumentation.Http
            .AddHttpClientInstrumentation()
            // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
            .AddOtlpExporter(x => x.ConfigureExporter(context.Configuration));
        })
        .WithMetrics(meterProviderBuilder =>
        {
            meterProviderBuilder
            // https://www.nuget.org/packages/OpenTelemetry.Instrumentation.Runtime
            .AddRuntimeInstrumentation()
            // https://www.nuget.org/packages/OpenTelemetry.Instrumentation.Http
            .AddHttpClientInstrumentation()
            // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
            .AddOtlpExporter(x => x.ConfigureExporter(context.Configuration));
        });

        services.AddHostedService<Worker>();
    })
    .Build();



host.Start();

host.WaitForShutdown();
