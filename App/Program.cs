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
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Qdrant.Client;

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
        collection.Configure<QdrantOptions>(context.Configuration.GetSection(QdrantOptions.SectionName));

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

        new List<string>
        {
            Globals.ChatClientKey_Ocr
            , Globals.ChatClientKey_InformationExtraction
        }.ForEach(chatClientKey =>
        {
            collection
            .AddKeyedChatClient(chatClientKey, serviceProvider =>
            {
                var openAiOptions = serviceProvider.GetRequiredService<IOptions<OpenAIOptions>>().Value;

                return new OpenAI.Chat.ChatClient(
                    chatClientKey switch
                    {
                        Globals.ChatClientKey_Ocr => openAiOptions.Ocr.Model,
                        Globals.ChatClientKey_InformationExtraction => openAiOptions.InformationExtraction.Model,
                        _ => throw new InvalidOperationException($"Unknown ChatClient key: {chatClientKey}")
                    },
                    new ApiKeyCredential(openAiOptions.ApiKey),
                    new OpenAI.OpenAIClientOptions
                    {
                        Endpoint = new Uri(openAiOptions.BaseUrl),
                        RetryPolicy = new ClientRetryPolicy(0),
                        NetworkTimeout = TimeSpan.FromSeconds(openAiOptions.NetworkTimeoutInSeconds)
                    })
                    .AsIChatClient();
            })
            .UseLogging()
            .UseOpenTelemetry();
        });

        collection
        .AddEmbeddingGenerator(serviceProvider =>
        {
            var openAiOptions = serviceProvider.GetRequiredService<IOptions<OpenAIOptions>>().Value;

            return new OpenAI.Embeddings.EmbeddingClient(
                openAiOptions.Embedding.Model,
                new ApiKeyCredential(openAiOptions.ApiKey),
                new OpenAI.OpenAIClientOptions
                {
                    Endpoint = new Uri(openAiOptions.BaseUrl),
                    RetryPolicy = new ClientRetryPolicy(0),
                    NetworkTimeout = TimeSpan.FromSeconds(openAiOptions.NetworkTimeoutInSeconds)
                }
            )
            .AsIEmbeddingGenerator();
        });

        collection
        .AddQdrantVectorStore(serviceProvider =>
        {
            var qdrantOptions = serviceProvider.GetRequiredService<IOptions<QdrantOptions>>().Value;
            
            return new QdrantClient(qdrantOptions.Host, grpcTimeout: TimeSpan.FromSeconds(qdrantOptions.GrpcTimeoutInSeconds));
        });

        // collection
        // .AddQdrantCollection(

        // );

        // collection.AddTransient<IOpenAIEndpoints, OpenAIEndpoints>();
        collection.AddTransient<IDocumentAnalyzer, DocumentAnalyzer>();
        collection.AddTransient<IPdfProcessingService, PdfProcessingService>();
        collection.AddTransient<IMarkdownGeneratorService, MarkdownGeneratorService>();
        collection.AddTransient<IInformationExtractionService, InformationExtractionService>();
        collection.AddTransient<IEmbeddingGeneratorService, EmbeddingGeneratorService>();

        collection.AddHostedService<Worker>();
    })
    .Build();

host.Start();

host.WaitForShutdown();
