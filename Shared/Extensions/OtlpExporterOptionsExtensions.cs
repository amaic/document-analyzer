using De.Amaic.Shared.Options;
using Microsoft.Extensions.Configuration;
using OpenTelemetry.Exporter;

namespace De.Amaic.Shared.Extensions
{
    public static class OtlpExporterOptionsExtensions
    {
        public static OtlpExporterOptions ConfigureExporter(this OtlpExporterOptions otlpExporterProtocol, IConfiguration configuration)
        {
            var otelOptions = configuration.GetSection(OtelOptions.SectionName).Get<OtelOptions>() ?? new OtelOptions();

            otlpExporterProtocol.Protocol = otelOptions.Protocol;
            otlpExporterProtocol.Endpoint = otelOptions.Endpoint;

            return otlpExporterProtocol;
        }
    }
}