using OpenTelemetry.Exporter;

namespace De.Amaic.Shared.Options
{
    public class OtelOptions
    {
        public const string SectionName = "Otel";

        public OtlpExportProtocol Protocol { get; set; } = OtlpExportProtocol.Grpc;

        public Uri Endpoint { get; set; } = new Uri("http://localhost:4317");
    }
}