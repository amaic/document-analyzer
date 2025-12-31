using System.ClientModel;
using System.ClientModel.Primitives;
using De.Amaic.Shared;
using De.Amaic.Shared.Extensions;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using De.Amaic.Shared.Services;
using De.Amaic.Shared.Types;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var appInfo = AppInfo.GetAppInfo<Program>();

var sharedOtelResourceBuilder =
    ResourceBuilder
    .CreateDefault()
    .AddService(serviceName: appInfo.Name, serviceVersion: appInfo.Version);

// https://www.nuget.org/packages/Microsoft.Extensions.Hosting
using var host = new HostBuilder()
    .ConfigureLogging((context, builder) =>
    {
        // https://www.nuget.org/packages/Microsoft.Extensions.Logging
        builder
        .AddConsole()
        // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
        .AddOpenTelemetry(options =>
        {
            options
            .SetResourceBuilder(sharedOtelResourceBuilder)
            // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
            .AddOtlpExporter(x => x.ConfigureExporter(context.Configuration));
        });
    })
    .ConfigureAppConfiguration((_, builder) =>
    {
        // https://www.nuget.org/packages/Microsoft.Extensions.Configuration
        builder
        .AddJsonFile("appsettings.json", optional: true)
        .AddEnvironmentVariables(prefix: "App_")
        .AddCommandLine(args);
    })
    .ConfigureServices((context, collection) =>
    {
        // https://learn.microsoft.com/en-us/dotnet/core/extensions/options
        collection.Configure<AppOptions>(context.Configuration.GetSection(AppOptions.SectionName));
        collection.Configure<OtelOptions>(context.Configuration.GetSection(OtelOptions.SectionName));
        collection.Configure<OpenAIOptions>(context.Configuration.GetSection(OpenAIOptions.SectionName));

        // https://www.nuget.org/packages/Microsoft.Extensions.Http
        collection.AddHttpClient(Globals.HttpClientFactory_OpenAIClient, (provider, client) =>
        {
            var openAIOptions = provider.GetRequiredService<IOptions<OpenAIOptions>>().Value;

            client.BaseAddress = new Uri(openAIOptions.BaseUrl);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAIOptions.ApiKey}");
        });

        collection
        .AddOpenTelemetry()
        .ConfigureResource(x => x.SetResourceBuilder(sharedOtelResourceBuilder))
        .WithTracing(builder =>
        {
            builder
            // https://www.nuget.org/packages/OpenTelemetry.Instrumentation.Http
            .AddHttpClientInstrumentation()
            // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
            .AddOtlpExporter(x => x.ConfigureExporter(context.Configuration))
            .AddSource(Globals.TracerProviderSourceName)
            ;
        })
        .WithMetrics(builder =>
        {
            builder
            // https://www.nuget.org/packages/OpenTelemetry.Instrumentation.Runtime
            .AddRuntimeInstrumentation()
            // https://www.nuget.org/packages/OpenTelemetry.Instrumentation.Http
            .AddHttpClientInstrumentation()
            // https://www.nuget.org/packages/OpenTelemetry.Exporter.OpenTelemetryProtocol
            .AddOtlpExporter(x => x.ConfigureExporter(context.Configuration));
        });

        collection.AddTransient<IOpenAIEndpoints, OpenAIEndpoints>();
        collection.AddTransient<IDocumentAnalyzer, DocumentAnalyzer>();
        collection.AddTransient<IPdfProcessingService, PdfProcessingService>();
        collection.AddTransient<IMarkdownGeneratorService, MarkdownGeneratorService>();
        collection.AddTransient<IInformationExtractionService, InformationExtractionService>();

        collection
        .AddKeyedChatClient(Globals.ChatClient_Key_Ocr, serviceProvider =>
        {
            var openAiOptions = serviceProvider.GetRequiredService<IOptions<OpenAIOptions>>().Value;

            return new ChatClient(
                openAiOptions.Ocr.Model,
                new ApiKeyCredential(openAiOptions.ApiKey),
                new OpenAI.OpenAIClientOptions
                {
                    Endpoint = new Uri(openAiOptions.BaseUrl),
                    RetryPolicy = new ClientRetryPolicy(0),
                    NetworkTimeout = TimeSpan.FromSeconds(openAiOptions.NetworkTimeoutInSeconds)
                })
                .AsIChatClient();
        })
        .UseLogging();

        collection
        .AddKeyedChatClient(Globals.ChatClient_Key_InformationExtraction, serviceProvider =>
        {
            var openAiOptions = serviceProvider.GetRequiredService<IOptions<OpenAIOptions>>().Value;

            return new ChatClient(
                openAiOptions.InformationExtraction.Model,
                new ApiKeyCredential(openAiOptions.ApiKey),
                new OpenAI.OpenAIClientOptions
                {
                    Endpoint = new Uri(openAiOptions.BaseUrl),
                    RetryPolicy = new ClientRetryPolicy(0),
                    NetworkTimeout = TimeSpan.FromSeconds(openAiOptions.NetworkTimeoutInSeconds)
                })
                .AsIChatClient();
        })
        .UseLogging();

        collection.AddHostedService<Worker>();
    })
    .Build();

host.Start();

host.WaitForShutdown();
